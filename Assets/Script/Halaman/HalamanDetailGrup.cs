using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HalamanDetailGrup : MonoBehaviour
{
    public Button TombolKembali;
    public Text TeksNamaGrup;
    public Image LatarPeran;
    public Text TeksPeran;
    public Text TeksRingkasan;
    public ProgressBarBulat ProgressBar;
    public Text TeksPersen;
    public Text TeksKodeUndangan;
    public Button TombolSalin;
    public Text TeksTombolSalin;

    public Transform DaftarAnggota;
    public KartuAnggota TemplateAnggota;
    public Button TombolCatatSetoran;
    public Button TombolKonfirmasi;
    public Text TeksTombolKonfirmasi;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private readonly List<KartuAnggota> _daftarKartu = new List<KartuAnggota>();

    private static readonly Color WarnaAdmin = new Color(0.839f, 0.675f, 0.173f, 1f);
    private static readonly Color WarnaAnggota = new Color(0.737f, 0.902f, 0.729f, 1f);
    private static readonly Color WarnaTeksAnggota = new Color(0.129f, 0.420f, 0.349f, 1f);

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolSalin != null)
            TombolSalin.onClick.AddListener(SalinKode);
        if (TombolCatatSetoran != null)
            TombolCatatSetoran.onClick.AddListener(KeSetoranGrup);
        if (TombolKonfirmasi != null)
            TombolKonfirmasi.onClick.AddListener(KeKonfirmasiSetoran);
        if (TemplateAnggota != null)
            TemplateAnggota.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (_sesi != null)
        {
            _sesi.OnGrupBerubah += SaatGrupBerubah;
            _sesi.OnAnggotaBerubah += SaatAnggotaBerubah;
            _sesi.OnSetoranGrupBerubah += SaatSetoranBerubah;
        }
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

        if (!_sesi.SudahMuatAnggota)
            Loading?.Tampilkan("Mohon tunggu, sedang mengambil data grup...");
        else
            Loading?.Sembunyikan();

        PerbaruiGrup();
        TampilkanAnggota(_sesi.AnggotaGrupDipilih);
        AturJumlahMenunggu(_sesi.SetoranMenungguDipilih.Count);
    }

    private void OnDisable()
    {
        if (_sesi != null)
        {
            _sesi.OnGrupBerubah -= SaatGrupBerubah;
            _sesi.OnAnggotaBerubah -= SaatAnggotaBerubah;
            _sesi.OnSetoranGrupBerubah -= SaatSetoranBerubah;
        }
    }

    private void PerbaruiGrup()
    {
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

        if (TeksRingkasan != null)
            TeksRingkasan.text =
                $"Terkumpul {BantuanUI.FormatRupiah(grup.Terkumpul)} dari {BantuanUI.FormatRupiah(grup.TargetNominal)}";

        if (ProgressBar != null)
            ProgressBar.AturProgress(grup.Progress);

        if (TeksPersen != null)
            TeksPersen.text = $"{grup.PersenProgress}% Terkumpul";

        if (TeksKodeUndangan != null)
            TeksKodeUndangan.text = grup.KodeUndangan;

        if (TeksTombolSalin != null)
            TeksTombolSalin.text = "SALIN";

        if (TombolKonfirmasi != null)
            TombolKonfirmasi.gameObject.SetActive(isAdmin);
    }

    private void AturJumlahMenunggu(int jumlah)
    {
        if (TeksTombolKonfirmasi != null)
            TeksTombolKonfirmasi.text = $"Konfirmasi Setoran [{jumlah}]";
    }

    private void SaatGrupBerubah(List<GrupTabungan> _) => PerbaruiGrup();

    private void SaatAnggotaBerubah(List<AnggotaGrup> anggota)
    {
        Loading?.Sembunyikan();
        TampilkanAnggota(anggota);
    }

    private void SaatSetoranBerubah(List<SetoranGrup> menunggu) => AturJumlahMenunggu(menunggu.Count);

    private void TampilkanAnggota(List<AnggotaGrup> anggota)
    {
        for (int i = 0; i < _daftarKartu.Count; i++)
        {
            if (_daftarKartu[i] != null)
                Destroy(_daftarKartu[i].gameObject);
        }
        _daftarKartu.Clear();

        if (anggota == null || TemplateAnggota == null || DaftarAnggota == null)
            return;

        for (int i = 0; i < anggota.Count; i++)
        {
            KartuAnggota kartu = Instantiate(TemplateAnggota, DaftarAnggota);
            kartu.gameObject.SetActive(true);
            kartu.IsiData(anggota[i]);
            _daftarKartu.Add(kartu);
        }
    }

    private void SalinKode()
    {
        GrupTabungan grup = _sesi.GrupDipilih;
        if (grup == null || string.IsNullOrEmpty(grup.KodeUndangan))
            return;

        GUIUtility.systemCopyBuffer = grup.KodeUndangan;
        if (TeksTombolSalin != null)
            TeksTombolSalin.text = "TERSALIN!";
        Popup?.TampilInfo("Kode Undangan Disalin", $"Kode \"{grup.KodeUndangan}\" siap dibagikan ke temanmu.");
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.TabunganBersama);
    private void KeSetoranGrup() => _sesi.PindahScene(NamaScene.SetoranGrup);
    private void KeKonfirmasiSetoran() => _sesi.PindahScene(NamaScene.KonfirmasiSetoran);
}

