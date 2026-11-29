using System;
using UnityEngine;
using UnityEngine.UI;

public class KartuKonfirmasi : MonoBehaviour
{
    public Text TeksNamaAnggota;
    public Text TeksCatatan;
    public Text TeksNominal;
    public Button TombolTolak;
    public Button TombolTerima;

    private SetoranGrup _setoran;
    private Action<SetoranGrup, bool> _saatDipilih;

    private void Awake()
    {
        if (TombolTolak != null)
            TombolTolak.onClick.AddListener(() => Pilih(false));
        if (TombolTerima != null)
            TombolTerima.onClick.AddListener(() => Pilih(true));
    }

    public void IsiData(SetoranGrup setoran, Action<SetoranGrup, bool> saatDipilih)
    {
        _setoran = setoran;
        _saatDipilih = saatDipilih;

        if (TeksNamaAnggota != null)
            TeksNamaAnggota.text = setoran.NamaAnggota;

        if (TeksCatatan != null)
        {
            bool adaCatatan = !string.IsNullOrWhiteSpace(setoran.Catatan);
            TeksCatatan.gameObject.SetActive(adaCatatan);
            if (adaCatatan) TeksCatatan.text = setoran.Catatan;
        }

        if (TeksNominal != null)
            TeksNominal.text = BantuanUI.FormatRupiah(setoran.Nominal);

        AturAktif(true);
    }

    public void AturAktif(bool aktif)
    {
        if (TombolTolak != null) TombolTolak.interactable = aktif;
        if (TombolTerima != null) TombolTerima.interactable = aktif;
    }

    private void Pilih(bool disetujui)
    {
        if (_setoran == null) return;
        AturAktif(false);
        _saatDipilih?.Invoke(_setoran, disetujui);
    }
}

