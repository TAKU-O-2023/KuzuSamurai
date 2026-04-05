using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace KuzuSamurai.UI
{
    public class EffectDirector : MonoBehaviour
    {
        [Header("CutIn UI")]
        [SerializeField] GameObject cutInRoot;
        [SerializeField] Image cutInImage;
        [SerializeField] TextMeshProUGUI cutInText;
        [SerializeField] CanvasGroup cutInCanvasGroup;

        [Header("Damage Popup")]
        [SerializeField] DamagePopup damagePopupPrefab;
        [SerializeField] Transform popupParent; // ★UIFrame を入れる
        [SerializeField] Camera worldCamera;

        [Header("Timings")]
        [SerializeField] float fadeIn = 0.08f;
        [SerializeField] float hold = 0.35f;
        [SerializeField] float fadeOut = 0.12f;

        public void Setup(Camera cam)
        {
            worldCamera = cam;
        }

        public IEnumerator PlayCutIn(Sprite sprite, string text)
        {
            if (cutInRoot) cutInRoot.SetActive(true);

            if (cutInImage) cutInImage.sprite = sprite;
            if (cutInText) cutInText.text = text;

            if (cutInCanvasGroup == null && cutInRoot != null)
                cutInCanvasGroup = cutInRoot.GetComponent<CanvasGroup>();

            if (cutInCanvasGroup != null)
            {
                cutInCanvasGroup.alpha = 0f;
                yield return Fade(cutInCanvasGroup, 0f, 1f, fadeIn);
                yield return WaitRealtime(hold);
                yield return Fade(cutInCanvasGroup, 1f, 0f, fadeOut);
            }
            else
            {
                yield return WaitRealtime(fadeIn + hold + fadeOut);
            }

            if (cutInRoot) cutInRoot.SetActive(false);
        }

        IEnumerator Fade(CanvasGroup cg, float a0, float a1, float dur)
        {
            float t = 0f;
            dur = Mathf.Max(0.001f, dur);
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / dur);
                cg.alpha = Mathf.Lerp(a0, a1, p);
                yield return null;
            }
            cg.alpha = a1;
        }

        IEnumerator WaitRealtime(float sec)
        {
            float t = 0f;
            while (t < sec)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        public void SpawnDamagePopup(Transform worldTarget, int damage)
        {
            if (damagePopupPrefab == null || popupParent == null) return;

            var popup = Instantiate(damagePopupPrefab, popupParent);

            // これが重要
            popup.transform.SetAsLastSibling();

            popup.Setup(worldTarget, damage, worldCamera != null ? worldCamera : Camera.main);
        }
    }
}