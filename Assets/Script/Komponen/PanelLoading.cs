using UnityEngine;
using UnityEngine.UI;

public class PanelLoading : MonoBehaviour
{
    public GameObject Panel;
    public Text TeksPesan;

    public void Tampilkan(string pesan = "Mohon tunggu, sedang mengambil data...")
    {
        if (TeksPesan != null && !string.IsNullOrWhiteSpace(pesan))
            TeksPesan.text = pesan;

        GameObject target = Panel != null ? Panel : gameObject;
        target.SetActive(true);
    }

    public void Sembunyikan()
    {
        GameObject target = Panel != null ? Panel : gameObject;
        target.SetActive(false);
    }
}

