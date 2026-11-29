using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HalamanDetailTabungan : MonoBehaviour
{
    public Button TombolKembali;
    public Text TeksHari;
    public Image GambarImpian;
    public GameObject WadahPlaceholder;
    public Text TeksJudul;
    public Text TeksRingkasan;
    public ProgressBarBulat ProgressBar;
    public Text TeksPersen;
    public Text TeksSisa;
    public Button TombolCatat;

    public Transform DaftarRiwayat;
    public ItemRiwayat TemplateRiwayat;
    public GameObject TeksKosong;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private readonly List<ItemRiwayat> _daftarItem = new List<ItemRiwayat>();

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolCatat != null)
            TombolCatat.onClick.AddListener(KeCatatTabungan);
        if (TemplateRiwayat != null)
            TemplateRiwayat.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (_sesi != null)
        {
            _sesi.OnTargetBerubah += SaatTargetBerubah;
            _sesi.OnRiwayatBerubah += SaatRiwayatBerubah;
        }
    }

    private void Start()
    {
        if (_sesi.PenggunaAktif == null)
        {
            _sesi.PindahScene(NamaScene.Login);
            return;
        }

        if (_sesi.TargetDipilih == null)
        {
            _sesi.PindahScene(NamaScene.Tabunganku);
            return;
        }

        if (!_sesi.SudahMuatRiwayat)
            Loading?.Tampilkan("Mohon tunggu, sedang mengambil riwayat...");
        else
            Loading?.Sembunyikan();

        PerbaruiDetail();
        TampilkanRiwayat(_sesi.RiwayatTargetDipilih);
    }

    private void OnDisable()
    {
        if (_sesi != null)
        {
            _sesi.OnTargetBerubah -= SaatTargetBerubah;
            _sesi.OnRiwayatBerubah -= SaatRiwayatBerubah;
        }
    }

    private void PerbaruiDetail()
    {
        TargetTabungan target = _sesi.TargetDipilih;
        if (target == null) return;

        if (TeksHari != null)
            TeksHari.text = $"Hari Ke-{target.LamaHari}";

        Sprite spr = BantuanUI.MuatGambar(target.PathGambar);
        bool adaGambar = !string.IsNullOrEmpty(target.PathGambar) && spr != null;
        if (GambarImpian != null)
        {
            GambarImpian.sprite = spr;
            GambarImpian.gameObject.SetActive(adaGambar);
        }
        if (WadahPlaceholder != null)
            WadahPlaceholder.SetActive(!adaGambar);

        if (TeksJudul != null)
            TeksJudul.text = target.Judul;

        if (TeksRingkasan != null)
            TeksRingkasan.text =
                $"Terkumpul {BantuanUI.FormatRupiah(target.Terkumpul)} dari {BantuanUI.FormatRupiah(target.TargetNominal)}";

        if (ProgressBar != null)
            ProgressBar.AturProgress(target.Progress);

        if (TeksPersen != null)
            TeksPersen.text = $"{target.PersenProgress}% tercapai";

        if (TeksSisa != null)
            TeksSisa.text = $"Sisa {BantuanUI.FormatRupiah(target.SisaTarget)}";

        if (TombolCatat != null)
            TombolCatat.interactable = !target.SudahTercapai;
    }

    private void SaatTargetBerubah(List<TargetTabungan> _) => PerbaruiDetail();

    private void SaatRiwayatBerubah(List<SetoranTabungan> riwayat)
    {
        Loading?.Sembunyikan();
        TampilkanRiwayat(riwayat);
    }

    private void TampilkanRiwayat(List<SetoranTabungan> riwayat)
    {
        for (int i = 0; i < _daftarItem.Count; i++)
        {
            if (_daftarItem[i] != null)
                Destroy(_daftarItem[i].gameObject);
        }
        _daftarItem.Clear();

        bool adaItem = riwayat != null && riwayat.Count > 0;
        if (TeksKosong != null)
            TeksKosong.SetActive(!adaItem);

        if (!adaItem || TemplateRiwayat == null || DaftarRiwayat == null)
            return;

        for (int i = 0; i < riwayat.Count; i++)
        {
            ItemRiwayat baris = Instantiate(TemplateRiwayat, DaftarRiwayat);
            baris.gameObject.SetActive(true);
            baris.IsiData(riwayat[i]);
            _daftarItem.Add(baris);
        }
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.Tabunganku);
    private void KeCatatTabungan() => _sesi.PindahScene(NamaScene.CatatTabungan);
}

