using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Maynabunk.Models;
using AppUserProfile = Maynabunk.Models.UserProfile;

namespace Maynabunk.Services
{
    public class AuthService
    {
        private FirebaseAuth Auth => FirebaseAuth.DefaultInstance;
        private DatabaseReference Root => FirebaseDatabase.DefaultInstance.RootReference;

        public FirebaseUser CurrentUser => Auth != null ? Auth.CurrentUser : null;

        public async Task<AppUserProfile> SignInAsync(string email, string password)
        {
            try
            {
                AuthResult result = await Auth.SignInWithEmailAndPasswordAsync(email, password);
                FirebaseUser user = result.User;
                await EnsureUserDocumentAsync(user.UserId, user.Email ?? email, user.DisplayName);
                AnalyticsService.LogLogin();
                return await FetchUserProfileAsync(user);
            }
            catch (Exception ex)
            {
                throw new Exception(MapAuthError(ex, "Gagal masuk. Periksa kembali email dan kata sandi."));
            }
        }

        public async Task<AppUserProfile> RegisterAsync(string email, string password, string displayName)
        {
            try
            {
                AuthResult result = await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
                FirebaseUser user = result.User;

                var profileUpdate = new UserProfileRequestCompat { DisplayName = displayName };
                await user.UpdateUserProfileAsync(new Firebase.Auth.UserProfile
                {
                    DisplayName = profileUpdate.DisplayName
                });

                await EnsureUserDocumentAsync(user.UserId, email, displayName);
                AnalyticsService.LogSignUp();
                return new AppUserProfile
                {
                    Uid = user.UserId,
                    Email = email,
                    DisplayName = displayName,
                    CreatedAtUtc = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                throw new Exception(MapAuthError(ex, "Gagal mendaftar. Coba lagi."));
            }
        }

        public async Task SendPasswordResetAsync(string email)
        {
            try
            {
                await Auth.SendPasswordResetEmailAsync(email);
            }
            catch (Exception ex)
            {
                throw new Exception(MapAuthError(ex, "Gagal mengirim email reset kata sandi."));
            }
        }

        public void SignOut()
        {
            AnalyticsService.LogLogout();
            Auth?.SignOut();
        }

        public async Task<Models.UserProfile> FetchUserProfileAsync(FirebaseUser user)
        {
            if (user == null) return null;

            DataSnapshot snap = await Root.Child("users").Child(user.UserId).GetValueAsync();
            if (snap.Exists)
            {
                string name = snap.Child("displayName").Value?.ToString();
                if (string.IsNullOrWhiteSpace(name))
                    name = string.IsNullOrWhiteSpace(user.DisplayName) ? "Penabung" : user.DisplayName;

                string email = snap.Child("email").Value?.ToString();
                if (string.IsNullOrWhiteSpace(email))
                    email = user.Email ?? string.Empty;

                return new Models.UserProfile
                {
                    Uid = user.UserId,
                    Email = email,
                    DisplayName = name,
                    CreatedAtUtc = DateTime.UtcNow
                };
            }

            return new Models.UserProfile
            {
                Uid = user.UserId,
                Email = user.Email ?? string.Empty,
                DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? "Penabung" : user.DisplayName,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        private async Task EnsureUserDocumentAsync(string uid, string email, string displayName)
        {
            DatabaseReference userRef = Root.Child("users").Child(uid);
            DataSnapshot snap = await userRef.GetValueAsync();
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Penabung" : displayName.Trim();

            if (!snap.Exists)
            {
                var data = new Dictionary<string, object>
                {
                    { "email", email ?? string.Empty },
                    { "displayName", safeName },
                    { "createdAt", ServerValue.Timestamp },
                    { "updatedAt", ServerValue.Timestamp }
                };
                await userRef.SetValueAsync(data);
            }
            else
            {
                var update = new Dictionary<string, object>
                {
                    { "updatedAt", ServerValue.Timestamp }
                };
                if (!string.IsNullOrWhiteSpace(displayName))
                    update["displayName"] = safeName;
                await userRef.UpdateChildrenAsync(update);
            }
        }

        private static string MapAuthError(Exception ex, string fallback)
        {
            Exception inner = ex is AggregateException agg && agg.InnerExceptions.Count > 0
                ? agg.InnerExceptions[0]
                : ex;

            if (inner is FirebaseException fbEx)
            {
                AuthError code = (AuthError)fbEx.ErrorCode;
                switch (code)
                {
                    case AuthError.InvalidEmail:
                        return "Format email tidak valid.";
                    case AuthError.WrongPassword:
                    case AuthError.InvalidCredential:
                        return "Email atau kata sandi salah.";
                    case AuthError.UserNotFound:
                        return "Akun dengan email ini belum terdaftar.";
                    case AuthError.EmailAlreadyInUse:
                        return "Email ini sudah terdaftar. Silakan masuk.";
                    case AuthError.WeakPassword:
                        return "Kata sandi terlalu lemah (minimal 6 karakter).";
                    case AuthError.NetworkRequestFailed:
                        return "Koneksi internet bermasalah. Periksa jaringan Anda.";
                    case AuthError.TooManyRequests:
                        return "Terlalu banyak percobaan. Coba beberapa saat lagi.";
                }
            }

            return string.IsNullOrWhiteSpace(inner.Message) ? fallback : fallback;
        }

        private struct UserProfileRequestCompat
        {
            public string DisplayName;
        }
    }
}
