using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HalamanTabunganku : MonoBehaviour
{
    public enum TabFilter { Semua, Aktif, Tercapai }

    public Button TombolKembali;
    public Button TombolMenu;
    public Button TabSemua;
    public Button TabAktif;
    public Button TabTercapai;
    public Image LatarTabSemua;
    public Image LatarTabAktif;
    public Image LatarTabTercapai;
    public Text TeksTabSemua;
    public Text TeksTabAktif;
    public Text TeksTabTercapai;

    public Text HeaderAktif;
    public Transform DaftarAktif;
    public Text HeaderTercapai;
    public Transform DaftarTercapai;
    public GameObject TeksKosong;
    public KartuTabungan TemplateKartu;
    public Button TombolTambah;

    public PanelMenu Menu;
    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private readonly List<KartuTabungan> _daftarKartu = new List<KartuTabungan>();
    private List<TargetTabungan> _semuaTarget = new List<TargetTabungan>();
    private TabFilter _tabAktif = TabFilter.Semua;

    private static readonly Color LatarTabOn = Color.white;
    private static readonly Color LatarTabOff = new Color(1f, 1f, 1f, 0f);
    private static readonly Color TeksTabOn = new Color(0.839f, 0.675f, 0.173f, 1f);
    private static readonly Color TeksTabOff = new Color(0.129f, 0.420f, 0.349f, 1f);

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolMenu != null)
            TombolMenu.onClick.AddListener(BukaMenu);
        if (TombolTambah != null)
            TombolTambah.onClick.AddListener(KeTambahImpian);

        if (TabSemua != null)
            TabSemua.onClick.AddListener(() => PilihTab(TabFilter.Semua));
        if (TabAktif != null)
            TabAktif.onClick.AddListener(() => PilihTab(TabFilter.Aktif));
        if (TabTercapai != null)
            TabTercapai.onClick.AddListener(() => PilihTab(TabFilter.Tercapai));

        if (TemplateKartu != null)
            TemplateKartu.gameObject.SetActive(false);

        PerbaruiTampilanTab();
    }

    private void OnEnable()
    {
        if (_sesi != null)
            _sesi.OnTargetBerubah += SaatTargetBerubah;

        if (Menu != null)
        {
            Menu.OnKeBeranda += Kembali;
            Menu.OnKeTabunganku += TutupMenu;
            Menu.OnKeTabunganBersama += KeTabunganBersama;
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

        _sesi.HapusListenerTarget();
        Menu?.AturProfil(_sesi.PenggunaAktif.Nama, _sesi.PenggunaAktif.Email);

        if (!_sesi.SudahMuatTarget)
            Loading?.Tampilkan("Mohon tunggu, sedang mengambil data...");
        else
            Loading?.Sembunyikan();

        AturDaftarTarget(_sesi.DaftarTarget);
    }

    private void OnDisable()
    {
        if (_sesi != null)
            _sesi.OnTargetBerubah -= SaatTargetBerubah;

        if (Menu != null)
        {
            Menu.OnKeBeranda -= Kembali;
            Menu.OnKeTabunganku -= TutupMenu;
            Menu.OnKeTabunganBersama -= KeTabunganBersama;
            Menu.OnKeTambahImpian -= KeTambahImpian;
            Menu.OnKeBuatGabungGrup -= KeBuatGabungGrup;
            Menu.OnKeluar -= KonfirmasiKeluar;
        }
    }

    private void SaatTargetBerubah(List<TargetTabungan> daftar)
    {
        Loading?.Sembunyikan();
        AturDaftarTarget(daftar);
    }

    private void AturDaftarTarget(List<TargetTabungan> daftar)
    {
        _semuaTarget = daftar ?? new List<TargetTabungan>();
        BangunUlangDaftar();
    }

    private void PilihTab(TabFilter tab)
    {
        _tabAktif = tab;
        PerbaruiTampilanTab();
        BangunUlangDaftar();
    }

    private void PerbaruiTampilanTab()
    {
        AturWarnaTab(LatarTabSemua, TeksTabSemua, _tabAktif == TabFilter.Semua);
        AturWarnaTab(LatarTabAktif, TeksTabAktif, _tabAktif == TabFilter.Aktif);
        AturWarnaTab(LatarTabTercapai, TeksTabTercapai, _tabAktif == TabFilter.Tercapai);
    }

    private static void AturWarnaTab(Image latar, Text teks, bool aktif)
    {
        if (latar != null) latar.color = aktif ? LatarTabOn : LatarTabOff;
        if (teks != null) teks.color = aktif ? TeksTabOn : TeksTabOff;
    }

    private void BangunUlangDaftar()
    {
        for (int i = 0; i < _daftarKartu.Count; i++)
        {
            if (_daftarKartu[i] != null)
                Destroy(_daftarKartu[i].gameObject);
        }
        _daftarKartu.Clear();

        var targetAktif = new List<TargetTabungan>();
        var targetTercapai = new List<TargetTabungan>();

        for (int i = 0; i < _semuaTarget.Count; i++)
        {
            if (_semuaTarget[i].SudahTercapai)
                targetTercapai.Add(_semuaTarget[i]);
            else
                targetAktif.Add(_semuaTarget[i]);
        }

        bool tampilAktif = (_tabAktif == TabFilter.Semua || _tabAktif == TabFilter.Aktif) && targetAktif.Count > 0;
        bool tampilTercapai = (_tabAktif == TabFilter.Semua || _tabAktif == TabFilter.Tercapai) && targetTercapai.Count > 0;

        if (HeaderAktif != null) HeaderAktif.gameObject.SetActive(tampilAktif);
        if (DaftarAktif != null) DaftarAktif.gameObject.SetActive(tampilAktif);
        if (HeaderTercapai != null) HeaderTercapai.gameObject.SetActive(tampilTercapai);
        if (DaftarTercapai != null) DaftarTercapai.gameObject.SetActive(tampilTercapai);
        if (TeksKosong != null) TeksKosong.SetActive(!tampilAktif && !tampilTercapai);

        if (TemplateKartu == null) return;

        if (tampilAktif && DaftarAktif != null)
        {
            for (int i = 0; i < targetAktif.Count; i++)
                BuatKartu(targetAktif[i], DaftarAktif);
        }

        if (tampilTercapai && DaftarTercapai != null)
        {
            for (int i = 0; i < targetTercapai.Count; i++)
                BuatKartu(targetTercapai[i], DaftarTercapai);
        }
    }

    private void BuatKartu(TargetTabungan target, Transform wadah)
    {
        KartuTabungan kartu = Instantiate(TemplateKartu, wadah);
        kartu.gameObject.SetActive(true);
        kartu.IsiData(target, BantuanUI.MuatGambar(target.PathGambar), PilihTarget);
        _daftarKartu.Add(kartu);
    }

    private void BukaMenu() => Menu?.BukaMenu();
    private void TutupMenu() => Menu?.TutupMenu();
    private void Kembali() => _sesi.PindahScene(NamaScene.Beranda);
    private void KeTambahImpian() => _sesi.PindahScene(NamaScene.TambahImpian);
    private void KeTabunganBersama() => _sesi.PindahScene(NamaScene.TabunganBersama);
    private void KeBuatGabungGrup() => _sesi.PindahScene(NamaScene.BuatGabungGrup);

    private void PilihTarget(TargetTabungan target)
    {
        _sesi.PilihTarget(target);
        _sesi.PindahScene(NamaScene.DetailTabungan);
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

