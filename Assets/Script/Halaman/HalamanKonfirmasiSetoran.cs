using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HalamanKonfirmasiSetoran : MonoBehaviour
{
    public Button TombolKembali;
    public Text TeksNamaGrup;
    public Transform DaftarMenunggu;
    public KartuKonfirmasi TemplateKartu;
    public GameObject TeksKosong;
    public Text TeksStatus;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private readonly List<KartuKonfirmasi> _daftarKartu = new List<KartuKonfirmasi>();
    private bool _sedangProses;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TemplateKartu != null)
            TemplateKartu.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (_sesi != null)
            _sesi.OnSetoranGrupBerubah += SaatSetoranBerubah;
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

        if (TeksNamaGrup != null)
            TeksNamaGrup.text = _sesi.GrupDipilih.Nama;
        AturStatus(string.Empty, false);
        TampilkanDaftar(_sesi.SetoranMenungguDipilih);
    }

    private void OnDisable()
    {
        if (_sesi != null)
            _sesi.OnSetoranGrupBerubah -= SaatSetoranBerubah;
    }

    private void SaatSetoranBerubah(List<SetoranGrup> menunggu) => TampilkanDaftar(menunggu);

    private void AturStatus(string pesan, bool error)
    {
        if (TeksStatus == null) return;
        TeksStatus.text = pesan ?? string.Empty;
        TeksStatus.gameObject.SetActive(!string.IsNullOrEmpty(pesan));
        TeksStatus.color = error
            ? new Color(0.75f, 0.18f, 0.18f, 1f)
            : new Color(0.13f, 0.42f, 0.35f, 1f);
    }

    private void TampilkanDaftar(List<SetoranGrup> menunggu)
    {
        for (int i = 0; i < _daftarKartu.Count; i++)
        {
            if (_daftarKartu[i] != null)
                Destroy(_daftarKartu[i].gameObject);
        }
        _daftarKartu.Clear();

        bool adaItem = menunggu != null && menunggu.Count > 0;
        if (TeksKosong != null)
            TeksKosong.SetActive(!adaItem);

        if (!adaItem || TemplateKartu == null || DaftarMenunggu == null)
            return;

        for (int i = 0; i < menunggu.Count; i++)
        {
            KartuKonfirmasi kartu = Instantiate(TemplateKartu, DaftarMenunggu);
            kartu.gameObject.SetActive(true);
            kartu.IsiData(menunggu[i], MintaKonfirmasi);
            _daftarKartu.Add(kartu);
        }
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.DetailGrup);

    private void MintaKonfirmasi(SetoranGrup setoran, bool disetujui)
    {
        if (_sedangProses || setoran == null) return;

        if (Popup != null)
        {
            string kataAksi = disetujui ? "Konfirmasi" : "Tolak";
            Popup.TampilKonfirmasi(
                $"{kataAksi} Setoran?",
                $"{kataAksi} setoran sebesar {BantuanUI.FormatRupiah(setoran.Nominal)} dari {setoran.NamaAnggota}?",
                kataAksi,
                "Batal",
                () => ProsesSetoran(setoran, disetujui),
                () => TampilkanDaftar(_sesi.SetoranMenungguDipilih));
        }
        else
        {
            ProsesSetoran(setoran, disetujui);
        }
    }

    private async void ProsesSetoran(SetoranGrup setoran, bool disetujui)
    {
        if (_sedangProses || _sesi.GrupDipilih == null || _sesi.PenggunaAktif == null) return;

        _sedangProses = true;
        Loading?.Tampilkan("Mohon tunggu, memproses setoran...");
        try
        {
            await _sesi.Grup.ProsesSetoranAsync(
                _sesi.GrupDipilih.Id,
                setoran,
                _sesi.PenggunaAktif.Uid,
                disetujui);

            _sesi.HapusSetoranMenungguLokal(setoran.Id);
            Loading?.Sembunyikan();
            _sedangProses = false;
            AturStatus(disetujui ? "Setoran dikonfirmasi." : "Setoran ditolak.", false);
        }
        catch (Exception ex)
        {
            _sedangProses = false;
            Loading?.Sembunyikan();
            AturStatus(ex.Message, true);
            TampilkanDaftar(_sesi.SetoranMenungguDipilih);
            Popup?.TampilInfo("Gagal Memproses", ex.Message);
        }
    }
}

