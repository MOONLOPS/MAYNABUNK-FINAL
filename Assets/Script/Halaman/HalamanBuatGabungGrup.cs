using System;
using UnityEngine;
using UnityEngine.UI;

public class HalamanBuatGabungGrup : MonoBehaviour
{
    public Button TombolKembali;
    public InputField InputNamaGrup;
    public InputField InputTarget;
    public InputField InputTenggat;
    public Button TombolBuat;
    public InputField InputKode;
    public Button TombolGabung;
    public Text TeksStatus;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private bool _sibuk;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolBuat != null)
            TombolBuat.onClick.AddListener(BuatGrup);
        if (TombolGabung != null)
            TombolGabung.onClick.AddListener(GabungGrup);
    }

    private void Start()
    {
        if (_sesi.PenggunaAktif == null)
        {
            _sesi.PindahScene(NamaScene.Login);
            return;
        }
        ResetForm();
    }

    private void ResetForm()
    {
        _sibuk = false;
        AturSibuk(false);
        if (InputNamaGrup != null) InputNamaGrup.text = string.Empty;
        if (InputTarget != null) InputTarget.text = string.Empty;
        if (InputTenggat != null) InputTenggat.text = string.Empty;
        if (InputKode != null) InputKode.text = string.Empty;
        AturStatus(string.Empty, false);
    }

    private void AturSibuk(bool sibuk)
    {
        _sibuk = sibuk;
        if (TombolBuat != null) TombolBuat.interactable = !sibuk;
        if (TombolGabung != null) TombolGabung.interactable = !sibuk;
    }

    private void AturStatus(string pesan, bool error)
    {
        if (TeksStatus == null) return;
        TeksStatus.text = pesan ?? string.Empty;
        TeksStatus.gameObject.SetActive(!string.IsNullOrEmpty(pesan));
        TeksStatus.color = error
            ? new Color(0.75f, 0.18f, 0.18f, 1f)
            : new Color(0.13f, 0.42f, 0.35f, 1f);
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.TabunganBersama);

    private async void BuatGrup()
    {
        if (_sibuk || _sesi.PenggunaAktif == null) return;

        string namaGrup = InputNamaGrup != null ? InputNamaGrup.text.Trim() : string.Empty;
        long target = BantuanUI.UbahKeAngka(InputTarget != null ? InputTarget.text : string.Empty);
        string tenggat = InputTenggat != null ? InputTenggat.text.Trim() : string.Empty;

        if (string.IsNullOrEmpty(namaGrup))
        {
            AturStatus("Masukkan nama grup terlebih dahulu.", true);
            return;
        }
        if (target <= 0)
        {
            AturStatus("Masukkan target jumlah lebih dari Rp 0.", true);
            return;
        }
        if (string.IsNullOrEmpty(tenggat))
            tenggat = BantuanUI.FormatTanggal(DateTime.UtcNow.AddMonths(1));

        AturStatus(string.Empty, false);
        AturSibuk(true);
        Loading?.Tampilkan("Mohon tunggu, membuat grup...");
        try
        {
            GrupTabungan grup = await _sesi.Grup.BuatGrupAsync(
                _sesi.PenggunaAktif.Uid,
                _sesi.PenggunaAktif.Nama,
                namaGrup,
                target,
                tenggat);

            AturSibuk(false);
            Loading?.Sembunyikan();
            _sesi.PilihGrup(grup);
            _sesi.PindahScene(NamaScene.DetailGrup);
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturStatus(ex.Message, true);
            Popup?.TampilInfo("Gagal Membuat Grup", ex.Message);
        }
    }

    private async void GabungGrup()
    {
        if (_sibuk || _sesi.PenggunaAktif == null) return;

        string kode = InputKode != null ? InputKode.text.Trim().ToUpperInvariant() : string.Empty;
        if (string.IsNullOrEmpty(kode) || kode.Length < 4)
        {
            AturStatus("Masukkan kode undangan yang valid.", true);
            return;
        }

        AturStatus(string.Empty, false);
        AturSibuk(true);
        Loading?.Tampilkan("Mohon tunggu, bergabung ke grup...");
        try
        {
            GrupTabungan grup = await _sesi.Grup.GabungGrupAsync(
                _sesi.PenggunaAktif.Uid,
                _sesi.PenggunaAktif.Nama,
                kode);

            AturSibuk(false);
            Loading?.Sembunyikan();
            _sesi.PilihGrup(grup);
            Popup?.TampilInfo(
                "Berhasil Bergabung",
                $"Kamu sekarang bergabung di grup \"{grup.Nama}\".",
                "Buka Grup",
                () => _sesi.PindahScene(NamaScene.DetailGrup));
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturStatus(ex.Message, true);
            Popup?.TampilInfo("Gagal Gabung Grup", ex.Message);
        }
    }
}

