using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LayananTabungan
{
    public Action PantauTarget(
        string uid,
        Action<List<TargetTabungan>> saatBerubah,
        Action<string> saatError)
    {
        return KlienDatabase.Pantau($"personalGoals/{uid}", raw =>
        {
            var daftar = new List<TargetTabungan>();
            Dictionary<string, object> map = KlienDatabase.KeDict(raw);
            if (map != null)
            {
                foreach (KeyValuePair<string, object> kv in map)
                {
                    Dictionary<string, object> item = KlienDatabase.KeDict(kv.Value);
                    if (item != null)
                        daftar.Add(PetaTarget(kv.Key, item));
                }
            }

            daftar.Sort((a, b) => b.DibuatUtc.CompareTo(a.DibuatUtc));
            saatBerubah?.Invoke(daftar);
        }, saatError);
    }

    public Action PantauSetoran(
        string uid,
        string idTarget,
        Action<List<SetoranTabungan>> saatBerubah,
        Action<string> saatError)
    {
        return KlienDatabase.Pantau($"personalDeposits/{uid}/{idTarget}", raw =>
        {
            var daftar = new List<SetoranTabungan>();
            Dictionary<string, object> map = KlienDatabase.KeDict(raw);
            if (map != null)
            {
                foreach (KeyValuePair<string, object> kv in map)
                {
                    Dictionary<string, object> item = KlienDatabase.KeDict(kv.Value);
                    if (item != null)
                        daftar.Add(PetaSetoran(kv.Key, item));
                }
            }

            daftar.Sort((a, b) => b.DibuatUtc.CompareTo(a.DibuatUtc));
            saatBerubah?.Invoke(daftar);
        }, saatError);
    }

    public async Task<TargetTabungan> BuatTargetAsync(string uid, string judul, long targetNominal, string pathGambar)
    {
        string kunciTarget = KlienDatabase.BuatKunciUnik();

        var data = new Dictionary<string, object>
        {
            { "title", judul.Trim() },
            { "targetAmount", targetNominal },
            { "collectedAmount", 0L },
            { "status", "active" },
            { "imagePath", pathGambar ?? string.Empty },
            { "createdAt", KlienDatabase.WaktuServer },
            { "updatedAt", KlienDatabase.WaktuServer }
        };

        await KlienDatabase.SimpanAsync($"personalGoals/{uid}/{kunciTarget}", data);
        LayananAnalitik.CatatTargetBaru(judul, targetNominal);

        return new TargetTabungan
        {
            Id = kunciTarget,
            Judul = judul.Trim(),
            TargetNominal = targetNominal,
            Terkumpul = 0L,
            Status = "active",
            PathGambar = pathGambar ?? string.Empty,
            DibuatUtc = DateTime.UtcNow,
            TercapaiUtc = null
        };
    }

    public async Task<(TargetTabungan target, bool baruTercapai)> CatatSetoranAsync(
        string uid,
        string idTarget,
        long nominal)
    {
        Dictionary<string, object> targetDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"personalGoals/{uid}/{idTarget}"));
        if (targetDict == null)
            throw new Exception("Target tabungan tidak ditemukan.");

        TargetTabungan saatIni = PetaTarget(idTarget, targetDict);
        bool sudahSebelumnya = saatIni.SudahTercapai;
        long totalBaru = saatIni.Terkumpul + nominal;
        bool sekarangTercapai = saatIni.TargetNominal > 0 && totalBaru >= saatIni.TargetNominal;
        bool baruTercapai = sekarangTercapai && !sudahSebelumnya;

        string kunciSetoran = KlienDatabase.BuatKunciUnik();
        string labelTanggal = BantuanUI.FormatTanggal(DateTime.UtcNow);

        var dataSetoran = new Dictionary<string, object>
        {
            { "amount", nominal },
            { "dateLabel", labelTanggal },
            { "createdAt", KlienDatabase.WaktuServer }
        };

        var pembaruan = new Dictionary<string, object>
        {
            { $"personalDeposits/{uid}/{idTarget}/{kunciSetoran}", dataSetoran },
            { $"personalGoals/{uid}/{idTarget}/collectedAmount", totalBaru },
            { $"personalGoals/{uid}/{idTarget}/status", sekarangTercapai ? "achieved" : "active" },
            { $"personalGoals/{uid}/{idTarget}/updatedAt", KlienDatabase.WaktuServer }
        };

        if (baruTercapai)
            pembaruan[$"personalGoals/{uid}/{idTarget}/achievedAt"] = KlienDatabase.WaktuServer;

        await KlienDatabase.PerbaruiAsync(string.Empty, pembaruan);

        saatIni.Terkumpul = totalBaru;
        saatIni.Status = sekarangTercapai ? "achieved" : "active";
        if (baruTercapai)
            saatIni.TercapaiUtc = DateTime.UtcNow;

        LayananAnalitik.CatatSetoranPribadi(nominal, baruTercapai);
        if (baruTercapai)
            LayananAnalitik.CatatTargetTercapai(saatIni.Judul, saatIni.LamaHari);

        return (saatIni, baruTercapai);
    }

    private static TargetTabungan PetaTarget(string id, IDictionary<string, object> doc)
    {
        return new TargetTabungan
        {
            Id = id,
            Judul = KlienDatabase.AmbilTeks(doc, "title"),
            TargetNominal = KlienDatabase.AmbilAngka(doc, "targetAmount"),
            Terkumpul = KlienDatabase.AmbilAngka(doc, "collectedAmount"),
            Status = KlienDatabase.AmbilTeks(doc, "status", "active"),
            PathGambar = KlienDatabase.AmbilTeks(doc, "imagePath"),
            DibuatUtc = KlienDatabase.AmbilTanggal(doc, "createdAt", DateTime.UtcNow),
            TercapaiUtc = KlienDatabase.AmbilTanggalOpsional(doc, "achievedAt")
        };
    }

    private static SetoranTabungan PetaSetoran(string id, IDictionary<string, object> doc)
    {
        return new SetoranTabungan
        {
            Id = id,
            Nominal = KlienDatabase.AmbilAngka(doc, "amount"),
            LabelTanggal = KlienDatabase.AmbilTeks(doc, "dateLabel"),
            DibuatUtc = KlienDatabase.AmbilTanggal(doc, "createdAt", DateTime.UtcNow)
        };
    }
}

