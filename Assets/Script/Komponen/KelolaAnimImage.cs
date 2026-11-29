using UnityEngine;

public class KelolaAnimImage : MonoBehaviour
{
    public GameObject PanelMenu;

    public void HidePanel()
    {
        if (PanelMenu != null)
            PanelMenu.SetActive(false);
    }
}

