using System;
using UnityEngine;
using UnityEngine.UI;

public class KartuGrup : MonoBehaviour
{
    public Text TeksNamaGrup;
    public Image LatarPeran;
    public Text TeksPeran;
    public Text TeksInfo;
    public ProgressBarBulat ProgressBar;
    public Text TeksRingkasan;
    public Text TeksPersen;
    public Button TombolKartu;

    private GrupTabungan _grup;
    private Action<GrupTabungan> _saatDipilih;

    private static readonly Color WarnaAdmin = new Color(0.839f, 0.675f, 0.173f, 1f);
    private static readonly Color WarnaAnggota = new Color(0.737f, 0.902f, 0.729f, 1f);
    private static readonly Color WarnaTeksAnggota = new Color(0.129f, 0.420f, 0.349f, 1f);

    private void Awake()
    {
        if (TombolKartu != null)
            TombolKartu.onClick.AddListener(() =>
            {
                if (_grup != null) _saatDipilih?.Invoke(_grup);
            });
    }

    public void IsiData(GrupTabungan grup, string uidAktif, Action<GrupTabungan> saatDipilih)
    {
        _grup = grup;
        _saatDipilih = saatDipilih;

        if (TeksNamaGrup != null)
            TeksNamaGrup.text = grup.Nama;

        bool isAdmin = grup.AdalahAdmin(uidAktif);
        if (LatarPeran != null)
            LatarPeran.color = isAdmin ? WarnaAdmin : WarnaAnggota;
        if (TeksPeran != null)
        {
            TeksPeran.text = isAdmin ? "Admin" : "Anggota";
            TeksPeran.color = isAdmin ? Color.white : WarnaTeksAnggota;
        }

        if (TeksInfo != null)
            TeksInfo.text = $"{grup.JumlahAnggota} anggota  -  tenggat {grup.Tenggat}";

        if (ProgressBar != null)
            ProgressBar.AturProgress(grup.Progress);

        if (TeksRingkasan != null)
            TeksRingkasan.text =
                $"{BantuanUI.FormatRupiah(grup.Terkumpul)} dari {BantuanUI.FormatRupiah(grup.TargetNominal)}";

        if (TeksPersen != null)
            TeksPersen.text = $"{grup.PersenProgress}%";
    }
}

