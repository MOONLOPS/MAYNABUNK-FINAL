using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class BantuanUI
{
    private static readonly CultureInfo BudayaId = new CultureInfo("id-ID");
    private static readonly char[] HurufKode = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray();
    private static readonly Dictionary<string, Sprite> CacheGambar = new Dictionary<string, Sprite>();
    private static Sprite _gambarDefault;

    public static string FormatRupiah(long nominal)
    {
        long aman = Math.Max(0L, nominal);
        return "Rp " + aman.ToString("N0", BudayaId);
    }

    public static string FormatTambahRupiah(long nominal)
    {
        long aman = Math.Max(0L, nominal);
        return "+Rp " + aman.ToString("N0", BudayaId);
    }

    public static string FormatTanggal(DateTime utcDate)
    {
        DateTime lokal = utcDate.Kind == DateTimeKind.Utc ? utcDate.ToLocalTime() : utcDate;
        return lokal.ToString("dd MMM yyyy", BudayaId);
    }

    public static long UbahKeAngka(string teks)
    {
        if (string.IsNullOrWhiteSpace(teks))
            return 0L;

        var sb = new StringBuilder(teks.Length);
        for (int i = 0; i < teks.Length; i++)
        {
            if (char.IsDigit(teks[i]))
                sb.Append(teks[i]);
        }

        if (sb.Length == 0)
            return 0L;

        return long.TryParse(sb.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long nilai)
            ? nilai
            : 0L;
    }

    public static string BuatKodeUndangan(int panjang = 6)
    {
        var rng = new System.Random(Guid.NewGuid().GetHashCode());
        var chars = new char[panjang];
        for (int i = 0; i < panjang; i++)
            chars[i] = HurufKode[rng.Next(HurufKode.Length)];
        return new string(chars);
    }

    public static string AmbilInisial(string nama)
    {
        if (string.IsNullOrWhiteSpace(nama))
            return "MB";

        string[] bagian = nama.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (bagian.Length == 1)
            return bagian[0].Substring(0, Math.Min(2, bagian[0].Length)).ToUpperInvariant();

        return (char.ToUpperInvariant(bagian[0][0]).ToString() + char.ToUpperInvariant(bagian[1][0])).ToUpperInvariant();
    }

    public static void AturGambarDefault(Sprite spriteDefault)
    {
        _gambarDefault = spriteDefault;
    }

    public static Sprite MuatGambar(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return _gambarDefault;

        if (CacheGambar.TryGetValue(path, out Sprite tersimpan) && tersimpan != null)
            return tersimpan;

        if (!File.Exists(path))
            return _gambarDefault;

        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tex.LoadImage(bytes))
            {
                Sprite spr = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
                CacheGambar[path] = spr;
                return spr;
            }
            UnityEngine.Object.Destroy(tex);
        }
        catch
        {
            // Abaikan berkas gambar rusak dan pakai gambar default.
        }

        return _gambarDefault;
    }
}

