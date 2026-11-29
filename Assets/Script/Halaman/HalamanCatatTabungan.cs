using System;
using UnityEngine;
using UnityEngine.UI;

public class HalamanCatatTabungan : MonoBehaviour
{
    public Button TombolKembali;
    public InputField InputNominal;
    public Button TombolNominal1;
    public Text TeksNominal1;
    public Button TombolNominal2;
    public Text TeksNominal2;
    public Button TombolNominal3;
    public Text TeksNominal3;
    public Text TeksTanggal;
    public Text TeksSisaPreview;
    public Text TeksError;
    public Button TombolSimpan;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;
    private readonly long[] _nilaiCepat = new long[] { 10000L, 25000L, 50000L };
    private bool _sibuk;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolKembali != null)
            TombolKembali.onClick.AddListener(Kembali);
        if (TombolSimpan != null)
            TombolSimpan.onClick.AddListener(SimpanSetoran);
        if (InputNominal != null)
            InputNominal.onValueChanged.AddListener(_ => PerbaruiPreviewSisa());

        if (TombolNominal1 != null) TombolNominal1.onClick.AddListener(() => PilihNominalCepat(0));
        if (TombolNominal2 != null) TombolNominal2.onClick.AddListener(() => PilihNominalCepat(1));
        if (TombolNominal3 != null) TombolNominal3.onClick.AddListener(() => PilihNominalCepat(2));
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

        _sibuk = false;
        AturSibuk(false);
        AturError(string.Empty);

        if (InputNominal != null)
            InputNominal.text = string.Empty;
        if (TeksTanggal != null)
            TeksTanggal.text = "Hari ini";

        if (TeksNominal1 != null) TeksNominal1.text = BantuanUI.FormatRupiah(_nilaiCepat[0]);
        if (TeksNominal2 != null) TeksNominal2.text = BantuanUI.FormatRupiah(_nilaiCepat[1]);
        if (TeksNominal3 != null) TeksNominal3.text = BantuanUI.FormatRupiah(_nilaiCepat[2]);

        PerbaruiPreviewSisa();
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

    private void PilihNominalCepat(int index)
    {
        if (index < 0 || index >= _nilaiCepat.Length || InputNominal == null)
            return;

        InputNominal.text = _nilaiCepat[index].ToString();
        PerbaruiPreviewSisa();
    }

    private void PerbaruiPreviewSisa()
    {
        if (TeksSisaPreview == null || _sesi.TargetDipilih == null)
            return;

        long masuk = BantuanUI.UbahKeAngka(InputNominal != null ? InputNominal.text : string.Empty);
        long sisaBaru = Math.Max(0L, _sesi.TargetDipilih.SisaTarget - masuk);
        TeksSisaPreview.supportRichText = true;
        TeksSisaPreview.text = $"Setelah ini, sisa target menjadi <b>{BantuanUI.FormatRupiah(sisaBaru)}</b>.";
    }

    private void Kembali() => _sesi.PindahScene(NamaScene.DetailTabungan);

    private async void SimpanSetoran()
    {
        if (_sibuk || _sesi.PenggunaAktif == null || _sesi.TargetDipilih == null) return;

        long nominal = BantuanUI.UbahKeAngka(InputNominal != null ? InputNominal.text : string.Empty);
        if (nominal <= 0)
        {
            AturError("Masukkan nominal tabungan lebih dari Rp 0.");
            return;
        }

        AturError(string.Empty);
        AturSibuk(true);
        Loading?.Tampilkan("Mohon tunggu, menyimpan setoran...");
        try
        {
            var (targetTerbaru, baruTercapai) = await _sesi.Tabungan.CatatSetoranAsync(
                _sesi.PenggunaAktif.Uid,
                _sesi.TargetDipilih.Id,
                nominal);

            AturSibuk(false);
            Loading?.Sembunyikan();
            if (targetTerbaru != null)
                _sesi.PerbaruiTargetDipilih(targetTerbaru);

            if (baruTercapai)
                _sesi.PindahScene(NamaScene.TargetTercapai);
            else
                _sesi.PindahScene(NamaScene.DetailTabungan);
        }
        catch (Exception ex)
        {
            AturSibuk(false);
            Loading?.Sembunyikan();
            AturError(ex.Message);
            Popup?.TampilInfo("Gagal Menyimpan", ex.Message);
        }
    }
}

