using System;
using UnityEngine;
using UnityEngine.UI;

public class HalamanLogin : MonoBehaviour
{
    public GameObject BagianNama;
    public InputField InputNama;
    public InputField InputEmail;
    public InputField InputPassword;
    public Text TeksJudul;
    public Text TeksSubJudul;
    public Button TombolLupaSandi;
    public Button TombolMasuk;
    public Text TeksTombolMasuk;
    public Button TombolGantiMode;
    public Text TeksGantiMode;
    public Text TeksStatus;

    public PanelLupaSandi LupaSandi;
    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private bool _modeDaftar;
    private bool _sibuk;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolMasuk != null)
            TombolMasuk.onClick.AddListener(Kirim);
        if (TombolGantiMode != null)
            TombolGantiMode.onClick.AddListener(GantiMode);
        if (TombolLupaSandi != null)
            TombolLupaSandi.onClick.AddListener(BukaLupaSandi);
    }

    private void OnEnable()
    {
        if (_sesi != null)
            _sesi.OnFirebaseSiap += SaatFirebaseSiap;
        if (LupaSandi != null)
            LupaSandi.OnKirimEmail += KirimResetSandi;
    }

    private void Start()
    {
        TerapkanModeUI();
        AturStatus(string.Empty, false);

        if (_sesi.Koneksi != null)
        {
            if (_sesi.Koneksi.Siap)
                SaatFirebaseSiap(true, string.Empty);
            else if (_sesi.Koneksi.AdaError)
                SaatFirebaseSiap(false, _sesi.Koneksi.PesanError);
        }
    }

    private void OnDisable()
    {
        if (_sesi != null)
            _sesi.OnFirebaseSiap -= SaatFirebaseSiap;
        if (LupaSandi != null)
            LupaSandi.OnKirimEmail -= KirimResetSandi;
    }

    private async void SaatFirebaseSiap(bool ok, string error)
    {
        if (!ok)
        {
            AturStatus(error, true);
            return;
        }

        if (_sesi.Auth.PenggunaFirebase != null)
        {
            Loading?.Tampilkan("Mohon tunggu, sedang masuk...");
            try
            {
                DataPengguna profil = await _sesi.Auth.AmbilProfilAsync(_sesi.Auth.PenggunaFirebase);
                Loading?.Sembunyikan();
                _sesi.MulaiSesi(profil);
                _sesi.PindahScene(NamaScene.Beranda);
            }
            catch
            {
                Loading?.Sembunyikan();
                ResetForm();
            }
        }
    }

    private void ResetForm()
    {
        _modeDaftar = false;
        AturSibuk(false);
        if (InputNama != null) InputNama.text = string.Empty;
        if (InputPassword != null) InputPassword.text = string.Empty;
        TerapkanModeUI();
        AturStatus(string.Empty, false);
    }

    private void AturSibuk(bool sibuk)
    {
        _sibuk = sibuk;
        if (TombolMasuk != null) TombolMasuk.interactable = !sibuk;
        if (TombolGantiMode != null) TombolGantiMode.interactable = !sibuk;
        if (TombolLupaSandi != null) TombolLupaSandi.interactable = !sibuk;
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

    private void GantiMode()
    {
        if (_sibuk) return;
        _modeDaftar = !_modeDaftar;
        TerapkanModeUI();
        AturStatus(string.Empty, false);
    }

    private void TerapkanModeUI()
    {
        if (BagianNama != null)
            BagianNama.SetActive(_modeDaftar);

        if (TombolLupaSandi != null)
            TombolLupaSandi.gameObject.SetActive(!_modeDaftar);

        if (TeksJudul != null)
            TeksJudul.text = _modeDaftar ? "Buat Akun Baru" : "Selamat Datang";

        if (TeksSubJudul != null)
            TeksSubJudul.text = _modeDaftar
                ? "Daftar untuk mulai menyisihkan tabungan impianmu."
                : "Masuk Untuk Lanjut Menabung Barang Impianmu.";

        if (TeksTombolMasuk != null)
            TeksTombolMasuk.text = _modeDaftar ? "Daftar" : "Masuk";

        if (TeksGantiMode != null)
        {
            TeksGantiMode.supportRichText = true;
            TeksGantiMode.text = _modeDaftar
                ? "Sudah punya akun? <color=#D6AC2C><b>Masuk</b></color>"
                : "Belum punya akun? <color=#D6AC2C><b>Daftar</b></color>";
        }
    }

    private void Kirim()
    {
        if (_sibuk) return;

        string email = InputEmail != null ? InputEmail.text.Trim() : string.Empty;
        string password = InputPassword != null ? InputPassword.text : string.Empty;
        string nama = InputNama != null ? InputNama.text.Trim() : string.Empty;

        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            AturStatus("Masukkan alamat email yang valid.", true);
            return;
        }

        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            AturStatus("Kata sandi minimal 6 karakter.", true);
            return;
        }

        if (_modeDaftar)
        {
            if (string.IsNullOrEmpty(nama))
            {
                AturStatus("Masukkan nama lengkapmu.", true);
                return;
            }
            ProsesDaftar(email, password, nama);
        }
        else
        {
            ProsesMasuk(email, password);
        }
    }

    private async void ProsesMasuk(string email, string password)
    {
        if (_sesi.Koneksi != null && !_sesi.Koneksi.Siap)
        {
            Popup?.TampilInfo("Firebase Belum Siap", _sesi.Koneksi.PesanError);
            return;
        }

        AturSibuk(true);
        AturStatus("Sedang masuk...", false);
        Loading?.Tampilkan("Mohon tunggu, sedang masuk...");

        try
        {
            DataPengguna profil = await _sesi.Auth.MasukAsync(email, password);
            AturSibuk(false);
            Loading?.Sembunyikan();
            _sesi.MulaiSesi(profil);
            _sesi.PindahScene(NamaScene.Beranda);
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturStatus(ex.Message, true);
            Popup?.TampilInfo("Gagal Masuk", ex.Message);
        }
    }

    private async void ProsesDaftar(string email, string password, string nama)
    {
        if (_sesi.Koneksi != null && !_sesi.Koneksi.Siap)
        {
            Popup?.TampilInfo("Firebase Belum Siap", _sesi.Koneksi.PesanError);
            return;
        }

        AturSibuk(true);
        AturStatus("Membuat akun...", false);
        Loading?.Tampilkan("Mohon tunggu, membuat akun...");

        try
        {
            DataPengguna profil = await _sesi.Auth.DaftarAsync(email, password, nama);
            AturSibuk(false);
            Loading?.Sembunyikan();
            _sesi.MulaiSesi(profil);
            _sesi.PindahScene(NamaScene.Beranda);
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturStatus(ex.Message, true);
            Popup?.TampilInfo("Gagal Daftar", ex.Message);
        }
    }

    private void BukaLupaSandi()
    {
        if (_sibuk || LupaSandi == null) return;
        string email = InputEmail != null ? InputEmail.text.Trim() : string.Empty;
        LupaSandi.Buka(email);
    }

    private async void KirimResetSandi(string email)
    {
        if (_sesi.Koneksi != null && !_sesi.Koneksi.Siap)
        {
            LupaSandi?.AturError(_sesi.Koneksi.PesanError);
            return;
        }

        LupaSandi?.AturSibuk(true);
        Loading?.Tampilkan("Mengirim tautan pemulihan...");
        try
        {
            await _sesi.Auth.KirimResetSandiAsync(email);
            LupaSandi?.AturSibuk(false);
            Loading?.Sembunyikan();
            LupaSandi?.Sembunyikan();
            Popup?.TampilInfo("Email Terkirim", $"Tautan reset kata sandi telah dikirim ke {email}.");
        }
        catch (Exception ex)
        {
            LupaSandi?.AturSibuk(false);
            Loading?.Sembunyikan();
            LupaSandi?.AturError(ex.Message);
        }
    }
}

