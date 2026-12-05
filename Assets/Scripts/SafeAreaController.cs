
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect ultimaSafeArea;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        AplicarSafeArea();
    }

    void Update()
    {
        if (Screen.safeArea != ultimaSafeArea)
        {
            AplicarSafeArea();
        }
    }

    void AplicarSafeArea()
    {
        Rect area = Screen.safeArea;
        ultimaSafeArea = area;

        Vector2 min = area.position;
        Vector2 max = area.position + area.size;

        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;

        rectTransform.anchorMin = min;
        rectTransform.anchorMax = max;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }
}
