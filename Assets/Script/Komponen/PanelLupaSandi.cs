using System;
using UnityEngine;
using UnityEngine.UI;

public class PanelLupaSandi : MonoBehaviour
{
    public GameObject Panel;
    public InputField InputEmail;
    public Text TeksError;
    public Button TombolKirim;
    public Button TombolBatal;

    public event Action<string> OnKirimEmail;
    private bool _sudahSiap;

    private void Awake()
    {
        PastikanTombol();
    }

    private void PastikanTombol()
    {
        if (_sudahSiap) return;
        _sudahSiap = true;

        if (TombolKirim != null)
            TombolKirim.onClick.AddListener(Kirim);
        if (TombolBatal != null)
            TombolBatal.onClick.AddListener(Sembunyikan);
    }

    public void Buka(string isiEmail = "")
    {
        PastikanTombol();

        if (InputEmail != null)
            InputEmail.text = isiEmail ?? string.Empty;

        AturError(string.Empty);
        AturSibuk(false);

        GameObject target = Panel != null ? Panel : gameObject;
        if (target != null)
        {
            target.SetActive(true);
            target.transform.SetAsLastSibling();
        }
    }

    public void Sembunyikan()
    {
        GameObject target = Panel != null ? Panel : gameObject;
        if (target != null)
            target.SetActive(false);
    }

    public void AturSibuk(bool sibuk)
    {
        if (TombolKirim != null) TombolKirim.interactable = !sibuk;
        if (TombolBatal != null) TombolBatal.interactable = !sibuk;
    }

    public void AturError(string pesan)
    {
        if (TeksError == null) return;
        TeksError.text = pesan ?? string.Empty;
        TeksError.gameObject.SetActive(!string.IsNullOrEmpty(pesan));
    }

    private void Kirim()
    {
        string email = InputEmail != null ? InputEmail.text.Trim() : string.Empty;
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            AturError("Masukkan alamat email yang valid.");
            return;
        }

        AturError(string.Empty);
        OnKirimEmail?.Invoke(email);
    }
}

