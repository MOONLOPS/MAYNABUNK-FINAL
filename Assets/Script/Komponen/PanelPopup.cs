using System;
using UnityEngine;
using UnityEngine.UI;

public class PanelPopup : MonoBehaviour
{
    public GameObject Panel;
    public Text TeksJudul;
    public Text TeksPesan;
    public Button TombolOke;
    public Text TeksTombolOke;
    public Button TombolBatal;
    public Text TeksTombolBatal;

    private Action _saatOke;
    private Action _saatBatal;

    private void Awake()
    {
        if (TombolOke != null)
        {
            TombolOke.onClick.AddListener(() =>
            {
                Action cb = _saatOke;
                Sembunyikan();
                cb?.Invoke();
            });
        }

        if (TombolBatal != null)
        {
            TombolBatal.onClick.AddListener(() =>
            {
                Action cb = _saatBatal;
                Sembunyikan();
                cb?.Invoke();
            });
        }

        Sembunyikan();
    }

    public void TampilInfo(string judul, string pesan, string teksOke = "OK", Action saatOke = null)
    {
        _saatOke = saatOke;
        _saatBatal = null;

        if (TeksJudul != null) TeksJudul.text = judul ?? string.Empty;
        if (TeksPesan != null) TeksPesan.text = pesan ?? string.Empty;
        if (TeksTombolOke != null) TeksTombolOke.text = teksOke;

        if (TombolOke != null) TombolOke.gameObject.SetActive(true);
        if (TombolBatal != null) TombolBatal.gameObject.SetActive(false);

        BukaPanel();
    }

    public void TampilKonfirmasi(string judul, string pesan, string teksOke, string teksBatal, Action saatOke, Action saatBatal = null)
    {
        _saatOke = saatOke;
        _saatBatal = saatBatal;

        if (TeksJudul != null) TeksJudul.text = judul ?? string.Empty;
        if (TeksPesan != null) TeksPesan.text = pesan ?? string.Empty;
        if (TeksTombolOke != null) TeksTombolOke.text = teksOke;
        if (TeksTombolBatal != null) TeksTombolBatal.text = teksBatal;

        if (TombolOke != null) TombolOke.gameObject.SetActive(true);
        if (TombolBatal != null) TombolBatal.gameObject.SetActive(true);

        BukaPanel();
    }

    public void Sembunyikan()
    {
        GameObject target = Panel != null ? Panel : gameObject;
        if (target != null) target.SetActive(false);
    }

    private void BukaPanel()
    {
        GameObject target = Panel != null ? Panel : gameObject;
        if (target != null)
        {
            target.SetActive(true);
            target.transform.SetAsLastSibling();
        }
    }
}

