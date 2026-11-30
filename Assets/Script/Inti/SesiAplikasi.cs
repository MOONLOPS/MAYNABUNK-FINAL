using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SesiAplikasi : MonoBehaviour
{
    public static SesiAplikasi Instance { get; private set; }

    public KoneksiFirebase Koneksi { get; private set; }
    public LayananAuth Auth { get; private set; }
    public LayananTabungan Tabungan { get; private set; }
    public LayananGrup Grup { get; private set; }

    public DataPengguna PenggunaAktif { get; set; }
    public List<TargetTabungan> DaftarTarget { get; private set; } = new List<TargetTabungan>();
    public TargetTabungan TargetDipilih { get; private set; }
    public List<SetoranTabungan> RiwayatTargetDipilih { get; private set; } = new List<SetoranTabungan>();

    public List<GrupTabungan> DaftarGrup { get; private set; } = new List<GrupTabungan>();
    public GrupTabungan GrupDipilih { get; private set; }
    public List<AnggotaGrup> AnggotaGrupDipilih { get; private set; } = new List<AnggotaGrup>();
    public List<SetoranGrup> SetoranGrupDipilih { get; private set; } = new List<SetoranGrup>();
    public List<SetoranGrup> SetoranMenungguDipilih { get; private set; } = new List<SetoranGrup>();

    public Sprite GambarDefault { get; set; }

    public bool SudahMuatTarget { get; private set; }
    public bool SudahMuatGrup { get; private set; }
    public bool SudahMuatRiwayat { get; private set; }
    public bool SudahMuatAnggota { get; private set; }

    public event Action<bool, string> OnFirebaseSiap;
    public event Action<List<TargetTabungan>> OnTargetBerubah;
    public event Action<List<SetoranTabungan>> OnRiwayatBerubah;
    public event Action<List<GrupTabungan>> OnGrupBerubah;
    public event Action<List<AnggotaGrup>> OnAnggotaBerubah;
    public event Action<List<SetoranGrup>> OnSetoranGrupBerubah;

    private readonly ConcurrentQueue<Action> _antreanUtama = new ConcurrentQueue<Action>();
    private Action _hentiTarget;
    private Action _hentiRiwayat;
    private Action _hentiGrup;
    private Action _hentiAnggota;
    private Action _hentiSetoranGrup;

    public static SesiAplikasi Ambil(Sprite gambarDefault = null)
    {
        if (Instance != null)
        {
            if (gambarDefault != null && Instance.GambarDefault == null)
            {
                Instance.GambarDefault = gambarDefault;
                BantuanUI.AturGambarDefault(gambarDefault);
            }
            return Instance;
        }

        var yangAda = FindFirstObjectByType<SesiAplikasi>();
        if (yangAda != null)
        {
            if (gambarDefault != null)
            {
                yangAda.GambarDefault = gambarDefault;
                BantuanUI.AturGambarDefault(gambarDefault);
            }
            return yangAda;
        }

        var go = new GameObject("SesiAplikasi");
        var sesi = go.AddComponent<SesiAplikasi>();
        if (gambarDefault != null)
        {
            sesi.GambarDefault = gambarDefault;
            BantuanUI.AturGambarDefault(gambarDefault);
        }
        return sesi;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Auth = new LayananAuth();
        Tabungan = new LayananTabungan();
        Grup = new LayananGrup();

        Koneksi = GetComponent<KoneksiFirebase>();
        if (Koneksi == null)
            Koneksi = gameObject.AddComponent<KoneksiFirebase>();

        Koneksi.OnSiap += TanganiFirebaseSiap;
        Koneksi.Inisialisasi();
    }

    private void Update()
    {
        while (_antreanUtama.TryDequeue(out Action aksi))
            aksi?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            if (Koneksi != null)
                Koneksi.OnSiap -= TanganiFirebaseSiap;
            TutupSemuaListener();
            KlienDatabase.TutupSemuaListener();
            Instance = null;
        }
    }

    private void OnApplicationQuit()
    {
        TutupSemuaListener();
        KlienDatabase.TutupSemuaListener();
    }

    private void JalankanDiUtama(Action aksi)
    {
        if (aksi != null)
            _antreanUtama.Enqueue(aksi);
    }

    private void TanganiFirebaseSiap(bool ok, string err)
    {
        OnFirebaseSiap?.Invoke(ok, err);
    }

    public void PindahScene(string namaScene)
    {
        LayananAnalitik.CatatHalaman(namaScene);
        SceneManager.LoadScene(namaScene);
    }

    public void MulaiSesi(DataPengguna profil)
    {
        PenggunaAktif = profil;
        if (PenggunaAktif == null) return;

        TutupSemuaListener();
        SudahMuatTarget = false;
        SudahMuatGrup = false;
        SudahMuatRiwayat = false;
        SudahMuatAnggota = false;

        _hentiTarget = Tabungan.PantauTarget(
            PenggunaAktif.Uid,
            daftar => JalankanDiUtama(() =>
            {
                SudahMuatTarget = true;
                DaftarTarget = daftar ?? new List<TargetTabungan>();
                if (TargetDipilih != null)
                {
                    TargetTabungan terbaru = DaftarTarget.Find(g => g.Id == TargetDipilih.Id);
                    if (terbaru != null) TargetDipilih = terbaru;
                }
                OnTargetBerubah?.Invoke(DaftarTarget);
            }),
            err => JalankanDiUtama(() =>
            {
                SudahMuatTarget = true;
                Debug.LogWarning("[Maynabunk] Pantau target: " + err);
                OnTargetBerubah?.Invoke(DaftarTarget);
            }));

        _hentiGrup = Grup.PantauGrupSaya(
            PenggunaAktif.Uid,
            daftar => JalankanDiUtama(() =>
            {
                SudahMuatGrup = true;
                DaftarGrup = daftar ?? new List<GrupTabungan>();
                if (GrupDipilih != null)
                {
                    GrupTabungan terbaru = DaftarGrup.Find(g => g.Id == GrupDipilih.Id);
                    if (terbaru != null) GrupDipilih = terbaru;
                }
                OnGrupBerubah?.Invoke(DaftarGrup);
            }),
            err => JalankanDiUtama(() =>
            {
                SudahMuatGrup = true;
                Debug.LogWarning("[Maynabunk] Pantau grup: " + err);
                OnGrupBerubah?.Invoke(DaftarGrup);
            }));
    }

    public void PilihTarget(TargetTabungan target)
    {
        TargetDipilih = target;
        RiwayatTargetDipilih = new List<SetoranTabungan>();
        SudahMuatRiwayat = false;
        HapusListenerTarget();

        if (PenggunaAktif == null || TargetDipilih == null) return;

        _hentiRiwayat = Tabungan.PantauSetoran(
            PenggunaAktif.Uid,
            TargetDipilih.Id,
            riwayat => JalankanDiUtama(() =>
            {
                SudahMuatRiwayat = true;
                RiwayatTargetDipilih = riwayat ?? new List<SetoranTabungan>();
                OnRiwayatBerubah?.Invoke(RiwayatTargetDipilih);
            }),
            err => JalankanDiUtama(() =>
            {
                SudahMuatRiwayat = true;
                Debug.LogWarning("[Maynabunk] Pantau riwayat tabungan: " + err);
                OnRiwayatBerubah?.Invoke(RiwayatTargetDipilih);
            }));
    }

    public void PerbaruiTargetDipilih(TargetTabungan target)
    {
        if (target != null)
            TargetDipilih = target;
    }

    public void HapusListenerTarget()
    {
        _hentiRiwayat?.Invoke();
        _hentiRiwayat = null;
    }

    public void PilihGrup(GrupTabungan grup)
    {
        GrupDipilih = grup;
        AnggotaGrupDipilih = new List<AnggotaGrup>();
        SetoranGrupDipilih = new List<SetoranGrup>();
        SetoranMenungguDipilih = new List<SetoranGrup>();
        SudahMuatAnggota = false;
        HapusListenerGrup();

        if (PenggunaAktif == null || GrupDipilih == null) return;

        _hentiAnggota = Grup.PantauAnggota(
            GrupDipilih.Id,
            anggota => JalankanDiUtama(() =>
            {
                SudahMuatAnggota = true;
                AnggotaGrupDipilih = anggota ?? new List<AnggotaGrup>();
                OnAnggotaBerubah?.Invoke(AnggotaGrupDipilih);
            }),
            err => JalankanDiUtama(() =>
            {
                SudahMuatAnggota = true;
                Debug.LogWarning("[Maynabunk] Pantau anggota grup: " + err);
                OnAnggotaBerubah?.Invoke(AnggotaGrupDipilih);
            }));

        _hentiSetoranGrup = Grup.PantauSetoran(
            GrupDipilih.Id,
            setoran => JalankanDiUtama(() =>
            {
                SetoranGrupDipilih = setoran ?? new List<SetoranGrup>();
                SetoranMenungguDipilih = SetoranGrupDipilih.FindAll(d => d.SedangMenunggu);
                OnSetoranGrupBerubah?.Invoke(SetoranMenungguDipilih);
            }),
            err => JalankanDiUtama(() => Debug.LogWarning("[Maynabunk] Pantau setoran grup: " + err)));
    }

    public void HapusListenerGrup()
    {
        _hentiAnggota?.Invoke();
        _hentiAnggota = null;
        _hentiSetoranGrup?.Invoke();
        _hentiSetoranGrup = null;
    }

    public void HapusSetoranMenungguLokal(string idSetoran)
    {
        if (string.IsNullOrEmpty(idSetoran)) return;

        SetoranMenungguDipilih.RemoveAll(d => d.Id == idSetoran);
        SetoranGrupDipilih.RemoveAll(d => d.Id == idSetoran);
        OnSetoranGrupBerubah?.Invoke(SetoranMenungguDipilih);
    }

    public void HapusGrupLokal(string idGrup)
    {
        if (string.IsNullOrEmpty(idGrup)) return;

        DaftarGrup.RemoveAll(g => g.Id == idGrup);
        if (GrupDipilih != null && GrupDipilih.Id == idGrup)
        {
            GrupDipilih = null;
            AnggotaGrupDipilih.Clear();
            SetoranGrupDipilih.Clear();
            SetoranMenungguDipilih.Clear();
            HapusListenerGrup();
        }
        OnGrupBerubah?.Invoke(DaftarGrup);
    }

    public void KeluarAkun()
    {
        TutupSemuaListener();
        Auth?.Keluar();
        PenggunaAktif = null;
        SudahMuatTarget = false;
        SudahMuatGrup = false;
        SudahMuatRiwayat = false;
        SudahMuatAnggota = false;
        DaftarTarget.Clear();
        DaftarGrup.Clear();
        TargetDipilih = null;
        GrupDipilih = null;
        RiwayatTargetDipilih.Clear();
        AnggotaGrupDipilih.Clear();
        SetoranGrupDipilih.Clear();
        SetoranMenungguDipilih.Clear();
        PindahScene(NamaScene.Login);
    }

    private void TutupSemuaListener()
    {
        _hentiTarget?.Invoke();
        _hentiTarget = null;
        _hentiGrup?.Invoke();
        _hentiGrup = null;
        HapusListenerTarget();
        HapusListenerGrup();
    }
}

