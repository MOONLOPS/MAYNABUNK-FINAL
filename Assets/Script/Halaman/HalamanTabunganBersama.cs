using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HalamanTabunganBersama : MonoBehaviour
{
    public Button TombolKembali;
    public Button TombolMenu;
    public Button TombolBuatGrup;
    public Button TombolGabungGrup;
    public Transform DaftarGrup;
    public KartuGrup TemplateKartu;
    public GameObject TeksKosong;

    public PanelMenu Menu;
    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private readonly List<KartuGrup> _daftarKartu = new List<KartuGrup>();

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolMenu != null)
            TombolMenu.onClick.AddListener(BukaMenu);
        if (TombolBuatGrup != null)
            TombolBuatGrup.onClick.AddListener(KeBuatGabungGrup);
        if (TombolGabungGrup != null)
            TombolGabungGrup.onClick.AddListener(KeBuatGabungGrup);
        if (TemplateKartu != null)
            TemplateKartu.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (_sesi != null)
            _sesi.OnGrupBerubah += SaatGrupBerubah;

        if (Menu != null)
        {
            Menu.OnKeBeranda += Kembali;
            Menu.OnKeTabunganku += KeTabunganku;
            Menu.OnKeTabunganBersama += TutupMenu;
            Menu.OnKeTambahImpian += KeTambahImpian;
            Menu.OnKeBuatGabungGrup += KeBuatGabungGrup;
            Menu.OnKeluar += KonfirmasiKeluar;
        }
    }

    private void Start()
    {
        if (_sesi.PenggunaAktif == null)
        {
            _sesi.PindahScene(NamaScene.Login);
            return;
        }

        _sesi.HapusListenerGrup();
        Menu?.AturProfil(_sesi.PenggunaAktif.Nama, _sesi.PenggunaAktif.Email);

        if (!_sesi.SudahMuatGrup)
            Loading?.Tampilkan("Mohon tunggu, sedang mengambil data...");
        else
            Loading?.Sembunyikan();

        TampilkanGrup(_sesi.DaftarGrup);
    }

    private void OnDisable()
    {
        if (_sesi != null)
            _sesi.OnGrupBerubah -= SaatGrupBerubah;

        if (Menu != null)
        {
            Menu.OnKeBeranda -= Kembali;
            Menu.OnKeTabunganku -= KeTabunganku;
            Menu.OnKeTabunganBersama -= TutupMenu;
            Menu.OnKeTambahImpian -= KeTambahImpian;
            Menu.OnKeBuatGabungGrup -= KeBuatGabungGrup;
            Menu.OnKeluar -= KonfirmasiKeluar;
        }
    }

    private void SaatGrupBerubah(List<GrupTabungan> grup)
    {
        Loading?.Sembunyikan();
        TampilkanGrup(grup);
    }

    private void TampilkanGrup(List<GrupTabungan> daftar)
    {
        for (int i = 0; i < _daftarKartu.Count; i++)
        {
            if (_daftarKartu[i] != null)
                Destroy(_daftarKartu[i].gameObject);
        }
        _daftarKartu.Clear();

        bool adaGrup = daftar != null && daftar.Count > 0;
        if (TeksKosong != null)
            TeksKosong.SetActive(!adaGrup);

        if (!adaGrup || TemplateKartu == null || DaftarGrup == null || _sesi.PenggunaAktif == null)
            return;

        string uidAktif = _sesi.PenggunaAktif.Uid;
        for (int i = 0; i < daftar.Count; i++)
        {
            KartuGrup kartu = Instantiate(TemplateKartu, DaftarGrup);
            kartu.gameObject.SetActive(true);
            kartu.IsiData(daftar[i], uidAktif, PilihGrup, KonfirmasiKeluarGrup, KonfirmasiHapusGrup);
            _daftarKartu.Add(kartu);
        }
    }

    private void BukaMenu() => Menu?.BukaMenu();
    private void TutupMenu() => Menu?.TutupMenu();
    private void Kembali() => _sesi.PindahScene(NamaScene.Beranda);
    private void KeTabunganku() => _sesi.PindahScene(NamaScene.Tabunganku);
    private void KeTambahImpian() => _sesi.PindahScene(NamaScene.TambahImpian);
    private void KeBuatGabungGrup() => _sesi.PindahScene(NamaScene.BuatGabungGrup);

    private void PilihGrup(GrupTabungan grup)
    {
        _sesi.PilihGrup(grup);
        _sesi.PindahScene(NamaScene.DetailGrup);
    }

    private void KonfirmasiKeluarGrup(GrupTabungan grup)
    {
        if (grup == null || _sesi.PenggunaAktif == null) return;

        bool isAdmin = grup.AdalahAdmin(_sesi.PenggunaAktif.Uid);
        string pesan = isAdmin && grup.DaftarIdAnggota.Count <= 1
            ? $"Kamu satu-satunya anggota di grup \"{grup.Nama}\". Keluar akan menghapus grup ini. Lanjutkan?"
            : (isAdmin
                ? $"Keluar dari grup \"{grup.Nama}\"? Peran admin akan dialihkan ke anggota lain."
                : $"Apakah kamu yakin ingin keluar dari grup \"{grup.Nama}\"?");

        if (Popup != null)
        {
            Popup.TampilKonfirmasi(
                "Keluar Grup",
                pesan,
                "Keluar",
                "Batal",
                () => ProsesKeluarGrup(grup));
        }
        else
        {
            ProsesKeluarGrup(grup);
        }
    }

    private async void ProsesKeluarGrup(GrupTabungan grup)
    {
        if (grup == null || _sesi.PenggunaAktif == null) return;

        Loading?.Tampilkan("Mohon tunggu, keluar dari grup...");
        try
        {
            await _sesi.Grup.KeluarGrupAsync(grup.Id, _sesi.PenggunaAktif.Uid);
            _sesi.HapusGrupLokal(grup.Id);
            Loading?.Sembunyikan();
        }
        catch (Exception ex)
        {
            Loading?.Sembunyikan();
            Popup?.TampilInfo("Gagal Keluar Grup", ex.Message);
        }
    }

    private void KonfirmasiHapusGrup(GrupTabungan grup)
    {
        if (grup == null || _sesi.PenggunaAktif == null) return;

        if (Popup != null)
        {
            Popup.TampilKonfirmasi(
                "Hapus Grup",
                $"Hapus permanen grup \"{grup.Nama}\"? Semua data anggota dan riwayat setoran di grup ini akan hilang.",
                "Hapus",
                "Batal",
                () => ProsesHapusGrup(grup));
        }
        else
        {
            ProsesHapusGrup(grup);
        }
    }

    private async void ProsesHapusGrup(GrupTabungan grup)
    {
        if (grup == null || _sesi.PenggunaAktif == null) return;

        Loading?.Tampilkan("Mohon tunggu, menghapus grup...");
        try
        {
            await _sesi.Grup.HapusGrupAsync(grup.Id, _sesi.PenggunaAktif.Uid);
            _sesi.HapusGrupLokal(grup.Id);
            Loading?.Sembunyikan();
        }
        catch (Exception ex)
        {
            Loading?.Sembunyikan();
            Popup?.TampilInfo("Gagal Hapus Grup", ex.Message);
        }
    }

    private void KonfirmasiKeluar()
    {
        if (Popup != null)
        {
            Popup.TampilKonfirmasi(
                "Keluar Akun",
                "Apakah kamu yakin ingin keluar dari akun MAYNABUNK?",
                "Keluar",
                "Batal",
                () => _sesi.KeluarAkun());
        }
        else
        {
            _sesi.KeluarAkun();
        }
    }
}

