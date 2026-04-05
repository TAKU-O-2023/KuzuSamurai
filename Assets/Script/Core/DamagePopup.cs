using System.Collections;
using UnityEngine;
using TMPro;

namespace KuzuSamurai.UI
{
    public class DamagePopup : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI text;
        [SerializeField] float life = 0.8f;
        [SerializeField] Vector3 worldOffset = new Vector3(0f, 1.5f, 0f);

        Transform _target;
        Camera _cam;

        RectTransform _rt;
        RectTransform _parentRect;
        Canvas _canvas;

        public void Setup(Transform target, int dmg, Camera cam)
        {
            _target = target;
            _cam = cam;

            if (text == null) text = GetComponentInChildren<TextMeshProUGUI>();
            if (text) text.text = dmg.ToString();

            _rt = transform as RectTransform;
            _canvas = GetComponentInParent<Canvas>();
            _parentRect = transform.parent as RectTransform;

            StartCoroutine(Life());
        }

        void Update()
        {
            if (_target == null) return;

            if (_cam == null) _cam = Camera.main;
            if (_canvas == null) _canvas = GetComponentInParent<Canvas>();
            if (_parentRect == null) _parentRect = transform.parent as RectTransform;
            if (_rt == null) _rt = transform as RectTransform;

            Vector3 sp3 = _cam.WorldToScreenPoint(_target.position + worldOffset);
            Vector2 screenPos = new Vector2(sp3.x, sp3.y);

            Camera uiCam = null;
            if (_canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                uiCam = _canvas.worldCamera;

            if (_parentRect != null)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _parentRect,
                    screenPos,
                    uiCam,
                    out var localPos
                );

                _rt.anchoredPosition = localPos;
            }
        }

        IEnumerator Life()
        {
            float t = 0f;
            while (t < life)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}