using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using UnityEngine;

public class LayananAuth
{
    private FirebaseAuth Auth => FirebaseAuth.DefaultInstance;

    public FirebaseUser PenggunaFirebase => Auth != null ? Auth.CurrentUser : null;

    public async Task<DataPengguna> MasukAsync(string email, string password)
    {
        try
        {
            AuthResult hasil = await Auth.SignInWithEmailAndPasswordAsync(email, password);
            FirebaseUser user = hasil.User;
            DataPengguna profil = await PastikanDataPenggunaAsync(user.UserId, user.Email ?? email, user.DisplayName);
            LayananAnalitik.CatatLogin();
            return profil;
        }
        catch (Exception ex)
        {
            Debug.LogError("[Maynabunk] LayananAuth.MasukAsync: " + ex);
            throw new Exception(TerjemahkanError(ex, "Gagal masuk. Periksa kembali email dan kata sandi."));
        }
    }

    public async Task<DataPengguna> DaftarAsync(string email, string password, string nama)
    {
        try
        {
            AuthResult hasil = await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
            FirebaseUser user = hasil.User;

            await user.UpdateUserProfileAsync(new UserProfile
            {
                DisplayName = nama
            });

            DataPengguna profil = await PastikanDataPenggunaAsync(user.UserId, email, nama);
            LayananAnalitik.CatatDaftar();
            return profil;
        }
        catch (Exception ex)
        {
            Debug.LogError("[Maynabunk] LayananAuth.DaftarAsync: " + ex);
            throw new Exception(TerjemahkanError(ex, "Gagal mendaftar. Coba lagi."));
        }
    }

    public async Task KirimResetSandiAsync(string email)
    {
        try
        {
            await Auth.SendPasswordResetEmailAsync(email);
        }
        catch (Exception ex)
        {
            Debug.LogError("[Maynabunk] LayananAuth.KirimResetSandiAsync: " + ex);
            throw new Exception(TerjemahkanError(ex, "Gagal mengirim email reset kata sandi."));
        }
    }

    public void Keluar()
    {
        LayananAnalitik.CatatKeluar();
        Auth?.SignOut();
    }

    public async Task<DataPengguna> AmbilProfilAsync(FirebaseUser user)
    {
        if (user == null) return null;

        Dictionary<string, object> dict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"users/{user.UserId}"));
        if (dict != null)
        {
            string nama = KlienDatabase.AmbilTeks(dict, "displayName");
            if (string.IsNullOrWhiteSpace(nama))
                nama = string.IsNullOrWhiteSpace(user.DisplayName) ? "Penabung" : user.DisplayName;

            string email = KlienDatabase.AmbilTeks(dict, "email");
            if (string.IsNullOrWhiteSpace(email))
                email = user.Email ?? string.Empty;

            return new DataPengguna
            {
                Uid = user.UserId,
                Email = email,
                Nama = nama,
                DibuatUtc = KlienDatabase.AmbilTanggal(dict, "createdAt", DateTime.UtcNow)
            };
        }

        return new DataPengguna
        {
            Uid = user.UserId,
            Email = user.Email ?? string.Empty,
            Nama = string.IsNullOrWhiteSpace(user.DisplayName) ? "Penabung" : user.DisplayName,
            DibuatUtc = DateTime.UtcNow
        };
    }

    private async Task<DataPengguna> PastikanDataPenggunaAsync(string uid, string email, string nama)
    {
        string userPath = $"users/{uid}";
        Dictionary<string, object> existing = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync(userPath));
        string namaAman = string.IsNullOrWhiteSpace(nama) ? "Penabung" : nama.Trim();

        if (existing == null)
        {
            var data = new Dictionary<string, object>
            {
                { "email", email ?? string.Empty },
                { "displayName", namaAman },
                { "createdAt", KlienDatabase.WaktuServer },
                { "updatedAt", KlienDatabase.WaktuServer }
            };
            await KlienDatabase.SimpanAsync(userPath, data);

            return new DataPengguna
            {
                Uid = uid,
                Email = email ?? string.Empty,
                Nama = namaAman,
                DibuatUtc = DateTime.UtcNow
            };
        }

        var pembaruan = new Dictionary<string, object>
        {
            { "updatedAt", KlienDatabase.WaktuServer }
        };
        if (!string.IsNullOrWhiteSpace(nama))
            pembaruan["displayName"] = namaAman;

        await KlienDatabase.PerbaruiAsync(userPath, pembaruan);

        string namaJadi = !string.IsNullOrWhiteSpace(nama)
            ? namaAman
            : KlienDatabase.AmbilTeks(existing, "displayName", "Penabung");
        string emailJadi = KlienDatabase.AmbilTeks(existing, "email", email ?? string.Empty);

        return new DataPengguna
        {
            Uid = uid,
            Email = emailJadi,
            Nama = string.IsNullOrWhiteSpace(namaJadi) ? "Penabung" : namaJadi,
            DibuatUtc = KlienDatabase.AmbilTanggal(existing, "createdAt", DateTime.UtcNow)
        };
    }

    private static string TerjemahkanError(Exception ex, string cadangan)
    {
        Exception inner = ex is AggregateException agg && agg.InnerExceptions.Count > 0
            ? agg.InnerExceptions[0]
            : ex;

        if (inner is FirebaseException fbEx)
        {
            AuthError kode = (AuthError)fbEx.ErrorCode;
            switch (kode)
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

        return string.IsNullOrWhiteSpace(inner.Message) ? cadangan : inner.Message;
    }
}

