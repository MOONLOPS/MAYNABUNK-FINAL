using UnityEngine;
using UnityEngine.UI;

public class ItemRiwayat : MonoBehaviour
{
    public Text TeksTanggal;
    public Text TeksNominal;

    public void IsiData(SetoranTabungan setoran)
    {
        if (TeksTanggal != null)
            TeksTanggal.text = !string.IsNullOrEmpty(setoran.LabelTanggal)
                ? setoran.LabelTanggal
                : BantuanUI.FormatTanggal(setoran.DibuatUtc);

        if (TeksNominal != null)
            TeksNominal.text = BantuanUI.FormatTambahRupiah(setoran.Nominal);
    }
}

