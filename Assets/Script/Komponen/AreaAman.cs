using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class AreaAman : MonoBehaviour
{
    private RectTransform _rect;
    private Rect _areaTerakhir = Rect.zero;
    private Vector2Int _ukuranLayarTerakhir = Vector2Int.zero;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        Terapkan();
    }

    private void Update()
    {
        if (Screen.safeArea != _areaTerakhir ||
            Screen.width != _ukuranLayarTerakhir.x ||
            Screen.height != _ukuranLayarTerakhir.y)
        {
            Terapkan();
        }
    }

    public void Terapkan()
    {
        if (_rect == null)
            _rect = GetComponent<RectTransform>();

        Rect safeArea = Screen.safeArea;
        _areaTerakhir = safeArea;
        _ukuranLayarTerakhir = new Vector2Int(Screen.width, Screen.height);

        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        _rect.anchorMin = anchorMin;
        _rect.anchorMax = anchorMax;
        _rect.offsetMin = Vector2.zero;
        _rect.offsetMax = Vector2.zero;
    }
}

