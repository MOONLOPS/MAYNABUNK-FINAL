using System;
using UnityEngine;
using UnityEngine.UI;

public class HalamanSetoranGrup : MonoBehaviour
{
    public Button TombolKembali;
    public Image LatarPeran;
    public Text TeksPeran;
    public Text TeksNamaGrup;
    public InputField InputNominal;
    public Text TeksTanggal;
    public InputField InputCatatan;
    public Text TeksInfo;
    public Text TeksError;
    public Button TombolKirim;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private bool _sibuk;

    private static readonly Color WarnaAdmin = new Color(0.839f, 0.675f, 0.173f, 1f);
    private static readonly Color WarnaAnggota = new Color(0.737f, 0.902f, 0.729f, 1f);
    private static readonly Color WarnaTeksAnggota = new Color(0.129f, 0.420f, 0.349f, 1f);

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolKirim != null)
            TombolKirim.onClick.AddListener(KirimSetoran);
    }

    private void Start()
    {
        if (_sesi.PenggunaAktif == null)
        {
            _sesi.PindahScene(NamaScene.Login);
            return;
        }

        if (_sesi.GrupDipilih == null)
        {
            _sesi.PindahScene(NamaScene.TabunganBersama);
            return;
        }

        AturTampilanAwal();
    }

    private void AturTampilanAwal()
    {
        _sibuk = false;
        AturSibuk(false);
        AturError(string.Empty);

        if (InputNominal != null) InputNominal.text = string.Empty;
        if (InputCatatan != null) InputCatatan.text = string.Empty;
        if (TeksTanggal != null) TeksTanggal.text = "Hari ini";

        GrupTabungan grup = _sesi.GrupDipilih;
        if (grup == null || _sesi.PenggunaAktif == null) return;

        if (TeksNamaGrup != null)
            TeksNamaGrup.text = grup.Nama;

        bool isAdmin = grup.AdalahAdmin(_sesi.PenggunaAktif.Uid);
        if (LatarPeran != null)
            LatarPeran.color = isAdmin ? WarnaAdmin : WarnaAnggota;
        if (TeksPeran != null)
        {
            TeksPeran.text = isAdmin ? "Admin" : "Anggota";
            TeksPeran.color = isAdmin ? Color.white : WarnaTeksAnggota;
        }

        if (TeksInfo != null)
        {
            TeksInfo.text = isAdmin
                ? "Sebagai admin grup, setoranmu akan langsung tercatat dan terkonfirmasi."
                : "Setoran berstatus Menunggu sampai dikonfirmasi admin grup.";
        }
    }

    private void AturSibuk(bool sibuk)
    {
        _sibuk = sibuk;
        if (TombolKirim != null) TombolKirim.interactable = !sibuk;
    }

    private void AturError(string pesan)
    {
        if (TeksError == null) return;
        TeksError.text = pesan ?? string.Empty;
        TeksError.gameObject.SetActive(!string.IsNullOrEmpty(pesan));
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.DetailGrup);

    private async void KirimSetoran()
    {
        if (_sibuk || _sesi.PenggunaAktif == null || _sesi.GrupDipilih == null) return;

        long nominal = BantuanUI.UbahKeAngka(InputNominal != null ? InputNominal.text : string.Empty);
        string catatan = InputCatatan != null ? InputCatatan.text.Trim() : string.Empty;

        if (nominal <= 0)
        {
            AturError("Masukkan nominal setoran lebih dari Rp 0.");
            return;
        }

        AturError(string.Empty);
        AturSibuk(true);
        Loading?.Tampilkan("Mohon tunggu, mengirim setoran...");
        try
        {
            await _sesi.Grup.KirimSetoranAsync(
                _sesi.GrupDipilih,
                _sesi.PenggunaAktif.Uid,
                _sesi.PenggunaAktif.Nama,
                nominal,
                catatan);

            AturSibuk(false);
            Loading?.Sembunyikan();
            bool isAdmin = _sesi.GrupDipilih.AdalahAdmin(_sesi.PenggunaAktif.Uid);
            string pesan = isAdmin
                ? "Setoran kamu langsung tercatat dan terkonfirmasi."
                : "Catatan setoran terkirim! Menunggu konfirmasi dari Admin grup.";

            Popup?.TampilInfo(
                "Setoran Terkirim",
                pesan,
                "Kembali ke Grup",
                () => _sesi.PindahScene(NamaScene.DetailGrup));
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturError(ex.Message);
            Popup?.TampilInfo("Gagal Mengirim Setoran", ex.Message);
        }
    }
}

