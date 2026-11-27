using TMPro;
using UnityEngine;

namespace Maynabunk.UI
{
    public class LoadingPanel : MonoBehaviour
    {
        public GameObject OverlayRoot;
        public TMP_Text MessageText;

        public void Show(string message = "Mohon tunggu, sedang mengambil data...")
        {
            if (MessageText != null && !string.IsNullOrWhiteSpace(message))
                MessageText.text = message;

            GameObject target = OverlayRoot != null ? OverlayRoot : gameObject;
            target.SetActive(true);
        }

        public void Hide()
        {
            GameObject target = OverlayRoot != null ? OverlayRoot : gameObject;
            target.SetActive(false);
        }
    }
}
