using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Maynabunk.Models;
using UnityEngine;
using AppUserProfile = Maynabunk.Models.UserProfile;

namespace Maynabunk.Services
{
    public class AuthService
    {
        private FirebaseAuth Auth => FirebaseAuth.DefaultInstance;

        public FirebaseUser CurrentUser => Auth != null ? Auth.CurrentUser : null;

        public async Task<AppUserProfile> SignInAsync(string email, string password)
        {
            try
            {
                AuthResult result = await Auth.SignInWithEmailAndPasswordAsync(email, password);
                FirebaseUser user = result.User;
                AppUserProfile profile = await EnsureUserDocumentAsync(user.UserId, user.Email ?? email, user.DisplayName);
                AnalyticsService.LogLogin();
                return profile;
            }
            catch (Exception ex)
            {
                Debug.LogError("[Maynabunk] AuthService.SignInAsync: " + ex);
                throw new Exception(MapAuthError(ex, "Gagal masuk. Periksa kembali email dan kata sandi."));
            }
        }

        public async Task<AppUserProfile> RegisterAsync(string email, string password, string displayName)
        {
            try
            {
                AuthResult result = await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
                FirebaseUser user = result.User;

                await user.UpdateUserProfileAsync(new Firebase.Auth.UserProfile
                {
                    DisplayName = displayName
                });

                AppUserProfile profile = await EnsureUserDocumentAsync(user.UserId, email, displayName);
                AnalyticsService.LogSignUp();
                return profile;
            }
            catch (Exception ex)
            {
                Debug.LogError("[Maynabunk] AuthService.RegisterAsync: " + ex);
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
                Debug.LogError("[Maynabunk] AuthService.SendPasswordResetAsync: " + ex);
                throw new Exception(MapAuthError(ex, "Gagal mengirim email reset kata sandi."));
            }
        }

        public void SignOut()
        {
            AnalyticsService.LogLogout();
            Auth?.SignOut();
        }

        public async Task<AppUserProfile> FetchUserProfileAsync(FirebaseUser user)
        {
            if (user == null) return null;

            Dictionary<string, object> dict = RtdbClient.AsDict(await RtdbClient.GetAsync($"users/{user.UserId}"));
            if (dict != null)
            {
                string name = RtdbClient.GetString(dict, "displayName");
                if (string.IsNullOrWhiteSpace(name))
                    name = string.IsNullOrWhiteSpace(user.DisplayName) ? "Penabung" : user.DisplayName;

                string email = RtdbClient.GetString(dict, "email");
                if (string.IsNullOrWhiteSpace(email))
                    email = user.Email ?? string.Empty;

                return new AppUserProfile
                {
                    Uid = user.UserId,
                    Email = email,
                    DisplayName = name,
                    CreatedAtUtc = RtdbClient.GetDate(dict, "createdAt", DateTime.UtcNow)
                };
            }

            return new AppUserProfile
            {
                Uid = user.UserId,
                Email = user.Email ?? string.Empty,
                DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? "Penabung" : user.DisplayName,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        private async Task<AppUserProfile> EnsureUserDocumentAsync(string uid, string email, string displayName)
        {
            string userPath = $"users/{uid}";
            Dictionary<string, object> existing = RtdbClient.AsDict(await RtdbClient.GetAsync(userPath));
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Penabung" : displayName.Trim();

            if (existing == null)
            {
                var data = new Dictionary<string, object>
                {
                    { "email", email ?? string.Empty },
                    { "displayName", safeName },
                    { "createdAt", RtdbClient.ServerTimestamp },
                    { "updatedAt", RtdbClient.ServerTimestamp }
                };
                await RtdbClient.SetAsync(userPath, data);

                return new AppUserProfile
                {
                    Uid = uid,
                    Email = email ?? string.Empty,
                    DisplayName = safeName,
                    CreatedAtUtc = DateTime.UtcNow
                };
            }

            var update = new Dictionary<string, object>
            {
                { "updatedAt", RtdbClient.ServerTimestamp }
            };
            if (!string.IsNullOrWhiteSpace(displayName))
                update["displayName"] = safeName;

            await RtdbClient.UpdateAsync(userPath, update);

            string resolvedName = !string.IsNullOrWhiteSpace(displayName)
                ? safeName
                : RtdbClient.GetString(existing, "displayName", "Penabung");
            string resolvedEmail = RtdbClient.GetString(existing, "email", email ?? string.Empty);

            return new AppUserProfile
            {
                Uid = uid,
                Email = resolvedEmail,
                DisplayName = string.IsNullOrWhiteSpace(resolvedName) ? "Penabung" : resolvedName,
                CreatedAtUtc = RtdbClient.GetDate(existing, "createdAt", DateTime.UtcNow)
            };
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

            if (inner is TaskCanceledException || inner is TimeoutException)
                return "Koneksi ke server habis waktu. Periksa internet Anda dan coba lagi.";

            return string.IsNullOrWhiteSpace(inner.Message) ? fallback : inner.Message;
        }
    }
}
