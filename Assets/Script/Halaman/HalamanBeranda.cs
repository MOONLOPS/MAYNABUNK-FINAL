using UnityEngine;
using UnityEngine.UI;

public class HalamanBeranda : MonoBehaviour
{
    public Button TombolMenu;
    public Button TombolKeluar;
    public Text TeksSapaan;
    public Button TombolTabunganku;
    public Button TombolTabunganBersama;

    public PanelMenu Menu;
    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolMenu != null)
            TombolMenu.onClick.AddListener(BukaMenu);
        if (TombolKeluar != null)
            TombolKeluar.onClick.AddListener(KonfirmasiKeluar);
        if (TombolTabunganku != null)
            TombolTabunganku.onClick.AddListener(KeTabunganku);
        if (TombolTabunganBersama != null)
            TombolTabunganBersama.onClick.AddListener(KeTabunganBersama);
    }

    private void OnEnable()
    {
        if (Menu != null)
        {
            Menu.OnKeBeranda += TutupMenu;
            Menu.OnKeTabunganku += KeTabunganku;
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

        string nama = string.IsNullOrWhiteSpace(_sesi.PenggunaAktif.Nama) ? "Penabung" : _sesi.PenggunaAktif.Nama.Trim();
        if (TeksSapaan != null)
            TeksSapaan.text = $"Selamat Datang {nama}";

        Menu?.AturProfil(_sesi.PenggunaAktif.Nama, _sesi.PenggunaAktif.Email);
    }

    private void OnDisable()
    {
        if (Menu != null)
        {
            Menu.OnKeBeranda -= TutupMenu;
            Menu.OnKeTabunganku -= KeTabunganku;
            Menu.OnKeTabunganBersama -= KeTabunganBersama;
            Menu.OnKeTambahImpian -= KeTambahImpian;
            Menu.OnKeBuatGabungGrup -= KeBuatGabungGrup;
            Menu.OnKeluar -= KonfirmasiKeluar;
        }
    }

    private void BukaMenu() => Menu?.BukaMenu();
    private void TutupMenu() => Menu?.TutupMenu();
    private void KeTabunganku() => _sesi.PindahScene(NamaScene.Tabunganku);
    private void KeTabunganBersama() => _sesi.PindahScene(NamaScene.TabunganBersama);
    private void KeTambahImpian() => _sesi.PindahScene(NamaScene.TambahImpian);
    private void KeBuatGabungGrup() => _sesi.PindahScene(NamaScene.BuatGabungGrup);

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

