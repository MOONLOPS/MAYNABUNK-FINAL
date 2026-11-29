using System;
using System.Collections.Generic;

[Serializable]
public class DataPengguna
{
    public string Uid;
    public string Email;
    public string Nama;
    public DateTime DibuatUtc;
}

[Serializable]
public class TargetTabungan
{
    public string Id;
    public string Judul;
    public long TargetNominal;
    public long Terkumpul;
    public string Status; // "active" atau "achieved"
    public string PathGambar;
    public DateTime DibuatUtc;
    public DateTime? TercapaiUtc;

    public bool SudahTercapai =>
        string.Equals(Status, "achieved", StringComparison.OrdinalIgnoreCase) ||
        (TargetNominal > 0 && Terkumpul >= TargetNominal);

    public float Progress =>
        TargetNominal <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)Terkumpul / TargetNominal));

    public int PersenProgress => (int)Math.Round(Progress * 100f);

    public long SisaTarget => Math.Max(0L, TargetNominal - Terkumpul);

    public int LamaHari
    {
        get
        {
            DateTime akhir = TercapaiUtc ?? DateTime.UtcNow;
            int hari = (int)Math.Floor((akhir.Date - DibuatUtc.Date).TotalDays) + 1;
            return Math.Max(1, hari);
        }
    }
}

[Serializable]
public class SetoranTabungan
{
    public string Id;
    public long Nominal;
    public string LabelTanggal;
    public DateTime DibuatUtc;
}

[Serializable]
public class GrupTabungan
{
    public string Id;
    public string Nama;
    public string KodeUndangan;
    public string IdAdmin;
    public long TargetNominal;
    public long Terkumpul;
    public string Tenggat;
    public List<string> DaftarIdAnggota = new List<string>();
    public int JumlahAnggota;
    public DateTime DibuatUtc;

    public float Progress =>
        TargetNominal <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)Terkumpul / TargetNominal));

    public int PersenProgress => (int)Math.Round(Progress * 100f);

    public bool AdalahAdmin(string uid) =>
        !string.IsNullOrEmpty(uid) && string.Equals(IdAdmin, uid, StringComparison.Ordinal);
}

[Serializable]
public class AnggotaGrup
{
    public string Uid;
    public string Nama;
    public string Peran; // "admin" atau "member"
    public long TotalTerkonfirmasi;
    public int JumlahMenunggu;
    public DateTime GabungUtc;

    public bool AdalahAdmin => string.Equals(Peran, "admin", StringComparison.OrdinalIgnoreCase);
    public bool AdaMenunggu => JumlahMenunggu > 0;
}

[Serializable]
public class SetoranGrup
{
    public string Id;
    public string IdAnggota;
    public string NamaAnggota;
    public long Nominal;
    public string Catatan;
    public string Status; // "pending", "confirmed", "rejected"
    public DateTime DibuatUtc;

    public bool SedangMenunggu => string.Equals(Status, "pending", StringComparison.OrdinalIgnoreCase);
}

