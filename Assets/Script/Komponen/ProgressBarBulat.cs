using UnityEngine;
using UnityEngine.UI;

public class ProgressBarBulat : MonoBehaviour
{
    public RectTransform RectIsi;
    public Image GambarIsi;

    public void AturProgress(float nilai)
    {
        float v = Mathf.Clamp01(nilai);
        if (RectIsi != null)
        {
            RectIsi.gameObject.SetActive(v > 0.001f);
            RectIsi.anchorMin = Vector2.zero;
            RectIsi.anchorMax = new Vector2(v, 1f);
            RectIsi.offsetMin = Vector2.zero;
            RectIsi.offsetMax = Vector2.zero;
        }
        else if (GambarIsi != null)
        {
            GambarIsi.fillAmount = v;
        }
    }
}

