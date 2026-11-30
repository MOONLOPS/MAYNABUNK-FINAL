using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LayananGrup
{
    public Action PantauGrupSaya(
        string uid,
        Action<List<GrupTabungan>> saatBerubah,
        Action<string> saatError)
    {
        object kunciSinkron = new object();
        bool ditutup = false;
        var cacheGrup = new Dictionary<string, GrupTabungan>();
        var listenerGrup = new Dictionary<string, Action>();

        void KirimDaftarTerurut()
        {
            List<GrupTabungan> daftar;
            lock (kunciSinkron)
            {
                if (ditutup) return;
                daftar = new List<GrupTabungan>(cacheGrup.Values);
            }
            daftar.Sort((a, b) => b.DibuatUtc.CompareTo(a.DibuatUtc));
            saatBerubah?.Invoke(daftar);
        }

        Action hentiUserGroups = KlienDatabase.Pantau($"userGroups/{uid}", raw =>
        {
            var idAktif = new HashSet<string>();
            Dictionary<string, object> mapGrupUser = KlienDatabase.KeDict(raw);
            if (mapGrupUser != null)
            {
                foreach (string kunci in mapGrupUser.Keys)
                {
                    if (!string.IsNullOrEmpty(kunci))
                        idAktif.Add(kunci);
                }
            }

            var lepas = new List<Action>();
            var pasang = new List<string>();

            lock (kunciSinkron)
            {
                if (ditutup) return;

                var idDihapus = new List<string>();
                foreach (string idAda in listenerGrup.Keys)
                {
                    if (!idAktif.Contains(idAda))
                        idDihapus.Add(idAda);
                }

                foreach (string id in idDihapus)
                {
                    lepas.Add(listenerGrup[id]);
                    listenerGrup.Remove(id);
                    cacheGrup.Remove(id);
                }

                foreach (string id in idAktif)
                {
                    if (!listenerGrup.ContainsKey(id))
                        pasang.Add(id);
                }
            }

            foreach (Action unsub in lepas)
                unsub?.Invoke();

            foreach (string idGrup in pasang)
            {
                Action hentiGrup = KlienDatabase.Pantau($"groups/{idGrup}", gRaw =>
                {
                    Dictionary<string, object> gDict = KlienDatabase.KeDict(gRaw);
                    lock (kunciSinkron)
                    {
                        if (ditutup) return;
                        if (gDict != null)
                            cacheGrup[idGrup] = PetaGrup(idGrup, gDict);
                        else
                            cacheGrup.Remove(idGrup);
                    }

                    KirimDaftarTerurut();
                }, gErr =>
                {
                    if (!string.IsNullOrEmpty(gErr) &&
                        (gErr.IndexOf("Permission denied", StringComparison.OrdinalIgnoreCase) >= 0 || gErr.Contains("401")))
                    {
                        lock (kunciSinkron)
                        {
                            if (ditutup) return;
                            cacheGrup.Remove(idGrup);
                        }
                        KirimDaftarTerurut();
                    }
                    else
                    {
                        saatError?.Invoke(gErr);
                    }
                });

                bool batalLangsung = false;
                lock (kunciSinkron)
                {
                    if (ditutup)
                        batalLangsung = true;
                    else
                        listenerGrup[idGrup] = hentiGrup;
                }

                if (batalLangsung)
                    hentiGrup?.Invoke();
            }

            if (idAktif.Count == 0 || lepas.Count > 0)
                KirimDaftarTerurut();
        }, saatError);

        return () =>
        {
            List<Action> aktif;
            lock (kunciSinkron)
            {
                ditutup = true;
                aktif = new List<Action>(listenerGrup.Values);
                listenerGrup.Clear();
                cacheGrup.Clear();
            }

            hentiUserGroups?.Invoke();
            foreach (Action unsub in aktif)
                unsub?.Invoke();
        };
    }

    public Action PantauAnggota(
        string idGrup,
        Action<List<AnggotaGrup>> saatBerubah,
        Action<string> saatError)
    {
        return KlienDatabase.Pantau($"groups/{idGrup}/members", raw =>
        {
            var daftar = new List<AnggotaGrup>();
            Dictionary<string, object> map = KlienDatabase.KeDict(raw);
            if (map != null)
            {
                foreach (KeyValuePair<string, object> kv in map)
                {
                    Dictionary<string, object> item = KlienDatabase.KeDict(kv.Value);
                    if (item != null)
                        daftar.Add(PetaAnggota(kv.Key, item));
                }
            }

            daftar.Sort((a, b) => b.TotalTerkonfirmasi.CompareTo(a.TotalTerkonfirmasi));
            saatBerubah?.Invoke(daftar);
        }, saatError);
    }

    public Action PantauSetoran(
        string idGrup,
        Action<List<SetoranGrup>> saatBerubah,
        Action<string> saatError)
    {
        return KlienDatabase.Pantau($"groups/{idGrup}/deposits", raw =>
        {
            var daftar = new List<SetoranGrup>();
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

    public async Task<GrupTabungan> BuatGrupAsync(
        string uid,
        string namaPengguna,
        string namaGrup,
        long targetNominal,
        string tenggat)
    {
        string kode = await BuatKodeUnikAsync();
        string kunciGrup = KlienDatabase.BuatKunciUnik();
        string namaAman = string.IsNullOrWhiteSpace(namaPengguna) ? "Admin" : namaPengguna.Trim();

        var dataGrup = new Dictionary<string, object>
        {
            { "name", namaGrup.Trim() },
            { "inviteCode", kode },
            { "adminId", uid },
            { "targetAmount", targetNominal },
            { "collectedAmount", 0L },
            { "deadline", tenggat.Trim() },
            { "memberCount", 1 },
            { "createdAt", KlienDatabase.WaktuServer },
            { "updatedAt", KlienDatabase.WaktuServer },
            { "memberIds", new Dictionary<string, object> { { uid, true } } },
            {
                "members", new Dictionary<string, object>
                {
                    {
                        uid, new Dictionary<string, object>
                        {
                            { "uid", uid },
                            { "displayName", namaAman },
                            { "role", "admin" },
                            { "totalConfirmed", 0L },
                            { "pendingCount", 0 },
                            { "joinedAt", KlienDatabase.WaktuServer }
                        }
                    }
                }
            }
        };

        var dataKode = new Dictionary<string, object>
        {
            { "groupId", kunciGrup },
            { "createdBy", uid },
            { "createdAt", KlienDatabase.WaktuServer }
        };

        var pembaruan = new Dictionary<string, object>
        {
            { $"groups/{kunciGrup}", dataGrup },
            { $"userGroups/{uid}/{kunciGrup}", true },
            { $"inviteCodes/{kode}", dataKode }
        };

        await KlienDatabase.PerbaruiAsync(string.Empty, pembaruan);
        LayananAnalitik.CatatGrupBaru(targetNominal);

        return new GrupTabungan
        {
            Id = kunciGrup,
            Nama = namaGrup.Trim(),
            KodeUndangan = kode,
            IdAdmin = uid,
            TargetNominal = targetNominal,
            Terkumpul = 0L,
            Tenggat = tenggat.Trim(),
            DaftarIdAnggota = new List<string> { uid },
            JumlahAnggota = 1,
            DibuatUtc = DateTime.UtcNow
        };
    }

    public async Task<GrupTabungan> GabungGrupAsync(string uid, string namaPengguna, string kodeUndangan)
    {
        string kodeBersih = (kodeUndangan ?? string.Empty).Trim().ToUpperInvariant();
        Dictionary<string, object> inviteDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"inviteCodes/{kodeBersih}"));
        if (inviteDict == null)
            throw new Exception("Kode undangan tidak ditemukan.");

        string idGrup = KlienDatabase.AmbilTeks(inviteDict, "groupId");
        if (string.IsNullOrEmpty(idGrup))
            throw new Exception("Kode undangan tidak valid.");

        object sudahGabung = await KlienDatabase.AmbilAsync($"userGroups/{uid}/{idGrup}");
        if (sudahGabung != null)
        {
            Dictionary<string, object> grupAdaDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"groups/{idGrup}"));
            if (grupAdaDict == null)
                throw new Exception("Grup tabungan tidak ditemukan.");
            return PetaGrup(idGrup, grupAdaDict);
        }

        string namaAman = string.IsNullOrWhiteSpace(namaPengguna) ? "Anggota" : namaPengguna.Trim();
        var dataAnggota = new Dictionary<string, object>
        {
            { "uid", uid },
            { "displayName", namaAman },
            { "role", "member" },
            { "totalConfirmed", 0L },
            { "pendingCount", 0 },
            { "joinedAt", KlienDatabase.WaktuServer }
        };

        var pembaruanGabung = new Dictionary<string, object>
        {
            { $"groups/{idGrup}/memberIds/{uid}", true },
            { $"groups/{idGrup}/members/{uid}", dataAnggota },
            { $"userGroups/{uid}/{idGrup}", true }
        };
        await KlienDatabase.PerbaruiAsync(string.Empty, pembaruanGabung);

        Dictionary<string, object> groupDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"groups/{idGrup}"));
        if (groupDict == null)
            throw new Exception("Grup tabungan tidak ditemukan.");

        GrupTabungan grup = PetaGrup(idGrup, groupDict);
        grup.JumlahAnggota = Math.Max(1, grup.DaftarIdAnggota.Count);

        await KlienDatabase.PerbaruiAsync($"groups/{idGrup}", new Dictionary<string, object>
        {
            { "memberCount", grup.JumlahAnggota },
            { "updatedAt", KlienDatabase.WaktuServer }
        });

        LayananAnalitik.CatatGabungGrup();
        return grup;
    }

    public async Task KirimSetoranAsync(
        GrupTabungan grup,
        string uid,
        string namaPengguna,
        long nominal,
        string catatan)
    {
        bool isAdmin = grup.AdalahAdmin(uid);
        string groupPath = $"groups/{grup.Id}";

        object rawCollected = await KlienDatabase.AmbilAsync($"{groupPath}/collectedAmount");
        Dictionary<string, object> memberDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"{groupPath}/members/{uid}"));
        if (memberDict == null)
            throw new Exception("Data grup atau anggota tidak ditemukan.");

        long groupCollected = rawCollected != null ? Convert.ToInt64(rawCollected) : 0L;
        long memberConfirmed = KlienDatabase.AmbilAngka(memberDict, "totalConfirmed");
        int memberPending = (int)KlienDatabase.AmbilAngka(memberDict, "pendingCount");

        string kunciSetoran = KlienDatabase.BuatKunciUnik();
        string namaAman = string.IsNullOrWhiteSpace(namaPengguna) ? "Anggota" : namaPengguna.Trim();

        var dataSetoran = new Dictionary<string, object>
        {
            { "memberId", uid },
            { "memberName", namaAman },
            { "amount", nominal },
            { "note", catatan ?? string.Empty },
            { "status", isAdmin ? "confirmed" : "pending" },
            { "createdAt", KlienDatabase.WaktuServer }
        };

        var pembaruan = new Dictionary<string, object>();
        if (isAdmin)
        {
            dataSetoran["reviewedAt"] = KlienDatabase.WaktuServer;
            dataSetoran["reviewedBy"] = uid;

            pembaruan["collectedAmount"] = groupCollected + nominal;
            pembaruan["updatedAt"] = KlienDatabase.WaktuServer;
            pembaruan[$"members/{uid}/totalConfirmed"] = memberConfirmed + nominal;
        }
        else
        {
            pembaruan[$"members/{uid}/pendingCount"] = memberPending + 1;
        }

        pembaruan[$"deposits/{kunciSetoran}"] = dataSetoran;

        await KlienDatabase.PerbaruiAsync(groupPath, pembaruan);
        LayananAnalitik.CatatSetoranGrup(nominal, isAdmin);
    }

    public async Task ProsesSetoranAsync(string idGrup, SetoranGrup setoran, string adminUid, bool disetujui)
    {
        string groupPath = $"groups/{idGrup}";
        Dictionary<string, object> depDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"{groupPath}/deposits/{setoran.Id}"));
        if (depDict == null)
            throw new Exception("Catatan setoran tidak ditemukan.");

        string currentStatus = KlienDatabase.AmbilTeks(depDict, "status");
        if (!string.Equals(currentStatus, "pending", StringComparison.OrdinalIgnoreCase))
            throw new Exception("Setoran ini sudah diproses.");

        object rawCollected = await KlienDatabase.AmbilAsync($"{groupPath}/collectedAmount");
        Dictionary<string, object> memberDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"{groupPath}/members/{setoran.IdAnggota}"));

        var pembaruan = new Dictionary<string, object>
        {
            { $"deposits/{setoran.Id}/status", disetujui ? "confirmed" : "rejected" },
            { $"deposits/{setoran.Id}/reviewedAt", KlienDatabase.WaktuServer },
            { $"deposits/{setoran.Id}/reviewedBy", adminUid }
        };

        if (memberDict != null)
        {
            int currentPending = (int)KlienDatabase.AmbilAngka(memberDict, "pendingCount");
            long currentConfirmed = KlienDatabase.AmbilAngka(memberDict, "totalConfirmed");
            pembaruan[$"members/{setoran.IdAnggota}/pendingCount"] = Math.Max(0, currentPending - 1);
            if (disetujui)
                pembaruan[$"members/{setoran.IdAnggota}/totalConfirmed"] = currentConfirmed + setoran.Nominal;
        }

        if (disetujui)
        {
            long groupCollected = rawCollected != null ? Convert.ToInt64(rawCollected) : 0L;
            pembaruan["collectedAmount"] = groupCollected + setoran.Nominal;
            pembaruan["updatedAt"] = KlienDatabase.WaktuServer;
        }

        await KlienDatabase.PerbaruiAsync(groupPath, pembaruan);
        LayananAnalitik.CatatKonfirmasiGrup(setoran.Nominal, disetujui);
    }

    public async Task HapusGrupAsync(string idGrup, string uidAdmin)
    {
        Dictionary<string, object> groupDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"groups/{idGrup}"));
        if (groupDict != null)
        {
            string adminId = KlienDatabase.AmbilTeks(groupDict, "adminId");
            if (!string.Equals(adminId, uidAdmin, StringComparison.Ordinal))
                throw new Exception("Hanya admin grup yang dapat menghapus grup.");
        }

        var pembaruan = new Dictionary<string, object>
        {
            { $"groups/{idGrup}", null },
            { $"userGroups/{uidAdmin}/{idGrup}", null }
        };

        await KlienDatabase.PerbaruiAsync(string.Empty, pembaruan);
    }

    public async Task KeluarGrupAsync(string idGrup, string uid)
    {
        Dictionary<string, object> groupDict = KlienDatabase.KeDict(await KlienDatabase.AmbilAsync($"groups/{idGrup}"));
        if (groupDict == null)
        {
            await KlienDatabase.PerbaruiAsync(string.Empty, new Dictionary<string, object>
            {
                { $"userGroups/{uid}/{idGrup}", null }
            });
            return;
        }

        GrupTabungan grup = PetaGrup(idGrup, groupDict);
        if (grup.AdalahAdmin(uid))
        {
            string penggantiUid = null;
            for (int i = 0; i < grup.DaftarIdAnggota.Count; i++)
            {
                string idAnggota = grup.DaftarIdAnggota[i];
                if (!string.IsNullOrEmpty(idAnggota) && !string.Equals(idAnggota, uid, StringComparison.Ordinal))
                {
                    penggantiUid = idAnggota;
                    break;
                }
            }

            if (string.IsNullOrEmpty(penggantiUid))
            {
                await HapusGrupAsync(idGrup, uid);
                return;
            }

            int sisaAnggota = Math.Max(1, grup.DaftarIdAnggota.Count - 1);
            var pembaruanAdmin = new Dictionary<string, object>
            {
                { $"groups/{idGrup}/adminId", penggantiUid },
                { $"groups/{idGrup}/members/{penggantiUid}/role", "admin" },
                { $"groups/{idGrup}/memberIds/{uid}", null },
                { $"groups/{idGrup}/members/{uid}", null },
                { $"groups/{idGrup}/memberCount", sisaAnggota },
                { $"groups/{idGrup}/updatedAt", KlienDatabase.WaktuServer },
                { $"userGroups/{uid}/{idGrup}", null }
            };
            await KlienDatabase.PerbaruiAsync(string.Empty, pembaruanAdmin);
            return;
        }

        int jumlahBaru = Math.Max(1, grup.DaftarIdAnggota.Count - 1);
        var pembaruanAnggota = new Dictionary<string, object>
        {
            { $"groups/{idGrup}/memberCount", jumlahBaru },
            { $"groups/{idGrup}/updatedAt", KlienDatabase.WaktuServer },
            { $"groups/{idGrup}/memberIds/{uid}", null },
            { $"groups/{idGrup}/members/{uid}", null },
            { $"userGroups/{uid}/{idGrup}", null }
        };
        await KlienDatabase.PerbaruiAsync(string.Empty, pembaruanAnggota);
    }

    private async Task<string> BuatKodeUnikAsync()
    {
        for (int coba = 0; coba < 5; coba++)
        {
            string kandidat = BantuanUI.BuatKodeUndangan(6);
            object sudahAda = await KlienDatabase.AmbilAsync($"inviteCodes/{kandidat}");
            if (sudahAda == null)
                return kandidat;
        }
        return BantuanUI.BuatKodeUndangan(8);
    }

    private static GrupTabungan PetaGrup(string id, IDictionary<string, object> doc)
    {
        var memberIds = new List<string>();
        if (doc.TryGetValue("memberIds", out object rawIds))
        {
            Dictionary<string, object> idsDict = KlienDatabase.KeDict(rawIds);
            if (idsDict != null)
            {
                foreach (string key in idsDict.Keys)
                {
                    if (!string.IsNullOrEmpty(key))
                        memberIds.Add(key);
                }
            }
        }

        return new GrupTabungan
        {
            Id = id,
            Nama = KlienDatabase.AmbilTeks(doc, "name"),
            KodeUndangan = KlienDatabase.AmbilTeks(doc, "inviteCode"),
            IdAdmin = KlienDatabase.AmbilTeks(doc, "adminId"),
            TargetNominal = KlienDatabase.AmbilAngka(doc, "targetAmount"),
            Terkumpul = KlienDatabase.AmbilAngka(doc, "collectedAmount"),
            Tenggat = KlienDatabase.AmbilTeks(doc, "deadline"),
            DaftarIdAnggota = memberIds,
            JumlahAnggota = Math.Max(memberIds.Count, (int)KlienDatabase.AmbilAngka(doc, "memberCount")),
            DibuatUtc = KlienDatabase.AmbilTanggal(doc, "createdAt", DateTime.UtcNow)
        };
    }

    private static AnggotaGrup PetaAnggota(string id, IDictionary<string, object> doc)
    {
        return new AnggotaGrup
        {
            Uid = KlienDatabase.AmbilTeks(doc, "uid", id),
            Nama = KlienDatabase.AmbilTeks(doc, "displayName", "Anggota"),
            Peran = KlienDatabase.AmbilTeks(doc, "role", "member"),
            TotalTerkonfirmasi = KlienDatabase.AmbilAngka(doc, "totalConfirmed"),
            JumlahMenunggu = (int)KlienDatabase.AmbilAngka(doc, "pendingCount"),
            GabungUtc = KlienDatabase.AmbilTanggal(doc, "joinedAt", DateTime.UtcNow)
        };
    }

    private static SetoranGrup PetaSetoran(string id, IDictionary<string, object> doc)
    {
        return new SetoranGrup
        {
            Id = id,
            IdAnggota = KlienDatabase.AmbilTeks(doc, "memberId"),
            NamaAnggota = KlienDatabase.AmbilTeks(doc, "memberName", "Anggota"),
            Nominal = KlienDatabase.AmbilAngka(doc, "amount"),
            Catatan = KlienDatabase.AmbilTeks(doc, "note"),
            Status = KlienDatabase.AmbilTeks(doc, "status", "pending"),
            DibuatUtc = KlienDatabase.AmbilTanggal(doc, "createdAt", DateTime.UtcNow)
        };
    }
}

