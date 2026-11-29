using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class HalamanTambahImpian : MonoBehaviour
{
    public Button TombolKembali;
    public Button TombolPilihGambar;
    public Image GambarPreview;
    public GameObject WadahPlaceholder;
    public Text TeksStatusGambar;
    public InputField InputJudul;
    public InputField InputTarget;
    public Text TeksError;
    public Button TombolSimpan;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private string _pathGambarDipilih = string.Empty;
    private bool _sibuk;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolPilihGambar != null)
            TombolPilihGambar.onClick.AddListener(PilihGambar);
        if (TombolSimpan != null)
            TombolSimpan.onClick.AddListener(SimpanTarget);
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
        _pathGambarDipilih = string.Empty;
        _sibuk = false;
        if (InputJudul != null) InputJudul.text = string.Empty;
        if (InputTarget != null) InputTarget.text = string.Empty;
        if (GambarPreview != null) GambarPreview.gameObject.SetActive(false);
        if (WadahPlaceholder != null) WadahPlaceholder.SetActive(true);
        if (TeksStatusGambar != null) TeksStatusGambar.text = "Unggah Gambar";
        AturError(string.Empty);
        AturSibuk(false);
    }

    private void AturSibuk(bool sibuk)
    {
        _sibuk = sibuk;
        if (TombolSimpan != null) TombolSimpan.interactable = !sibuk;
    }

    private void AturError(string pesan)
    {
        if (TeksError == null) return;
        TeksError.text = pesan ?? string.Empty;
        TeksError.gameObject.SetActive(!string.IsNullOrEmpty(pesan));
    }

    private void PilihGambar()
    {
#if UNITY_EDITOR
        string path = UnityEditor.EditorUtility.OpenFilePanel("Pilih Gambar Impian", "", "png,jpg,jpeg");
        if (!string.IsNullOrEmpty(path) && File.Exists(path))
        {
            string dir = Path.Combine(Application.persistentDataPath, "dreams");
            Directory.CreateDirectory(dir);
            string dest = Path.Combine(dir, Guid.NewGuid().ToString("N") + Path.GetExtension(path));
            File.Copy(path, dest, true);
            TerapkanGambar(dest);
            return;
        }
#endif
        if (TeksStatusGambar != null)
            TeksStatusGambar.text = string.IsNullOrEmpty(_pathGambarDipilih)
                ? "Gambar default siap dipakai"
                : Path.GetFileName(_pathGambarDipilih);
    }

    private void TerapkanGambar(string path)
    {
        _pathGambarDipilih = path ?? string.Empty;
        Sprite spr = BantuanUI.MuatGambar(_pathGambarDipilih);
        bool adaGambar = !string.IsNullOrEmpty(_pathGambarDipilih) && spr != null;

        if (GambarPreview != null)
        {
            GambarPreview.sprite = spr;
            GambarPreview.gameObject.SetActive(adaGambar);
        }
        if (WadahPlaceholder != null)
            WadahPlaceholder.SetActive(!adaGambar);
        if (TeksStatusGambar != null)
            TeksStatusGambar.text = adaGambar ? "Ganti Gambar" : "Unggah Gambar";
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.Tabunganku);

    private async void SimpanTarget()
    {
        if (_sibuk || _sesi.PenggunaAktif == null) return;

        string judul = InputJudul != null ? InputJudul.text.Trim() : string.Empty;
        long target = BantuanUI.UbahKeAngka(InputTarget != null ? InputTarget.text : string.Empty);

        if (string.IsNullOrEmpty(judul))
        {
            AturError("Masukkan nama barang atau impianmu.");
            return;
        }

        if (target <= 0)
        {
            AturError("Masukkan nominal harga target lebih dari Rp 0.");
            return;
        }

        AturError(string.Empty);
        AturSibuk(true);
        Loading?.Tampilkan("Mohon tunggu, menyimpan target...");
        try
        {
            TargetTabungan dibuat = await _sesi.Tabungan.BuatTargetAsync(
                _sesi.PenggunaAktif.Uid,
                judul,
                target,
                _pathGambarDipilih);

            AturSibuk(false);
            Loading?.Sembunyikan();
            _sesi.PilihTarget(dibuat);
            _sesi.PindahScene(NamaScene.DetailTabungan);
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturError(ex.Message);
            Popup?.TampilInfo("Gagal Membuat Target", ex.Message);
        }
    }
}

