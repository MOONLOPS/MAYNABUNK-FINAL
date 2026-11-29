using UnityEngine;
using UnityEngine.UI;

public class KartuAnggota : MonoBehaviour
{
    public Text TeksInisial;
    public Text TeksNama;
    public Text TeksTotal;
    public Image LatarStatus;
    public Text TeksStatus;

    private static readonly Color WarnaKonfirmasi = new Color(0.839f, 0.675f, 0.173f, 1f);
    private static readonly Color WarnaMenunggu = new Color(0.961f, 0.886f, 0.624f, 1f);
    private static readonly Color WarnaTeksMenunggu = new Color(0.129f, 0.420f, 0.349f, 1f);

    public void IsiData(AnggotaGrup anggota)
    {
        if (TeksInisial != null)
            TeksInisial.text = BantuanUI.AmbilInisial(anggota.Nama);

        if (TeksNama != null)
            TeksNama.text = anggota.Nama;

        if (TeksTotal != null)
            TeksTotal.text = $"Total {BantuanUI.FormatRupiah(anggota.TotalTerkonfirmasi)}";

        bool adaMenunggu = anggota.AdaMenunggu;
        if (LatarStatus != null)
            LatarStatus.color = adaMenunggu ? WarnaMenunggu : WarnaKonfirmasi;

        if (TeksStatus != null)
        {
            TeksStatus.text = adaMenunggu ? "Menunggu" : "Dikonfirmasi";
            TeksStatus.color = adaMenunggu ? WarnaTeksMenunggu : Color.white;
        }
    }
}

