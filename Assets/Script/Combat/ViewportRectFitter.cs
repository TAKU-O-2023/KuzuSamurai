using UnityEngine;

[ExecuteAlways]
public class ViewportRectFitter : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (targetCamera == null || rt == null) return;

        Rect r = targetCamera.rect;

        rt.anchorMin = new Vector2(r.xMin, r.yMin);
        rt.anchorMax = new Vector2(r.xMax, r.yMax);

        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }
}