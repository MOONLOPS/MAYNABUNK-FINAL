using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class RoundedProgressBar : MonoBehaviour
    {
        public RectTransform FillRect;
        public Image FillImage;

        public void SetProgress(float value)
        {
            float v = Mathf.Clamp01(value);
            if (FillRect != null)
            {
                FillRect.gameObject.SetActive(v > 0.001f);
                FillRect.anchorMin = Vector2.zero;
                FillRect.anchorMax = new Vector2(v, 1f);
                FillRect.offsetMin = Vector2.zero;
                FillRect.offsetMax = Vector2.zero;
            }
            else if (FillImage != null)
            {
                FillImage.fillAmount = v;
            }
        }
    }
}

