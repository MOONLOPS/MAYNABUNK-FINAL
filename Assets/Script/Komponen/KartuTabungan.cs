using System;
using UnityEngine;
using UnityEngine.UI;

public class KartuTabungan : MonoBehaviour
{
    public Image Gambar;
    public Text TeksJudul;
    public GameObject WadahProgress;
    public ProgressBarBulat ProgressBar;
    public Text TeksInfo;
    public Text TeksTanggalTercapai;
    public Button TombolKartu;

    private TargetTabungan _target;
    private Action<TargetTabungan> _saatDipilih;

    private void Awake()
    {
        if (TombolKartu != null)
            TombolKartu.onClick.AddListener(() =>
            {
                if (_target != null) _saatDipilih?.Invoke(_target);
            });
    }

    public void IsiData(TargetTabungan target, Sprite gambarImpian, Action<TargetTabungan> saatDipilih)
    {
        _target = target;
        _saatDipilih = saatDipilih;

        if (TeksJudul != null)
            TeksJudul.text = target.Judul;

        if (Gambar != null && gambarImpian != null)
            Gambar.sprite = gambarImpian;

        bool tercapai = target.SudahTercapai;
        if (WadahProgress != null)
            WadahProgress.SetActive(!tercapai);

        if (ProgressBar != null)
            ProgressBar.AturProgress(target.Progress);

        if (TeksInfo != null)
            TeksInfo.text = $"{BantuanUI.FormatRupiah(target.Terkumpul)} / {BantuanUI.FormatRupiah(target.TargetNominal)} - {target.PersenProgress}%";

        if (TeksTanggalTercapai != null)
        {
            TeksTanggalTercapai.gameObject.SetActive(tercapai);
            if (tercapai)
            {
                string tglSelesai = BantuanUI.FormatTanggal(target.TercapaiUtc ?? DateTime.UtcNow);
                TeksTanggalTercapai.text = $"Tercapai dalam {target.LamaHari} hari - selesai {tglSelesai}";
            }
        }
    }
}

