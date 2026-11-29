using UnityEngine;
using UnityEngine.UI;

public class HalamanTargetTercapai : MonoBehaviour
{
    public Image GambarImpian;
    public Text TeksPlaceholder;
    public Text TeksJudul;
    public Text TeksTotal;
    public Text TeksLama;
    public Button TombolBuatBaru;
    public Button TombolKeDaftar;

    public PanelLoading Loading;
    public PanelPopup Popup;
    public Sprite GambarDefault;

    private SesiAplikasi _sesi;

    private void Awake()
    {
        _sesi = SesiAplikasi.Ambil(GambarDefault);

        if (TombolBuatBaru != null)
            TombolBuatBaru.onClick.AddListener(() => _sesi.PindahScene(NamaScene.TambahImpian));
        if (TombolKeDaftar != null)
            TombolKeDaftar.onClick.AddListener(() => _sesi.PindahScene(NamaScene.Tabunganku));
    }

    private void Start()
    {
        if (_sesi.PenggunaAktif == null)
        {
            _sesi.PindahScene(NamaScene.Login);
            return;
        }

        TargetTabungan target = _sesi.TargetDipilih;
        if (target == null) return;

        Sprite spr = BantuanUI.MuatGambar(target.PathGambar);
        bool adaGambar = !string.IsNullOrEmpty(target.PathGambar) && spr != null;
        if (GambarImpian != null)
        {
            GambarImpian.sprite = spr;
            GambarImpian.gameObject.SetActive(adaGambar);
        }
        if (TeksPlaceholder != null)
            TeksPlaceholder.gameObject.SetActive(!adaGambar);

        if (TeksJudul != null)
            TeksJudul.text = target.Judul;
        if (TeksTotal != null)
            TeksTotal.text = BantuanUI.FormatRupiah(target.Terkumpul);
        if (TeksLama != null)
            TeksLama.text = $"{target.LamaHari} hari";
    }
}

