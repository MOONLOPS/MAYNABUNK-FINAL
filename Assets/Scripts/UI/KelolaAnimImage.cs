using UnityEngine;

namespace Maynabunk.UI
{
    /// <summary>
    /// Attached to the MenuDrawer GameObject that holds the Animator so the CloseMenu Animation Event
    /// can deactivate PanelMenu right after the slide-out animation finishes.
    /// </summary>
    public class KelolaAnimImage : MonoBehaviour
    {
        public GameObject PanelMenu;

        public void HidePanel()
        {
            if (PanelMenu != null)
                PanelMenu.SetActive(false);
        }
    }
}
