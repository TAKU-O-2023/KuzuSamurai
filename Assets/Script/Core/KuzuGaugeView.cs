using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KuzuSamurai.UI
{
    public class KuzuGaugeView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] Image fillImage;          // KUZUgauge_Fill の Image
        [SerializeField] TextMeshProUGUI text;     // GaugeText など任意

        public void SetGauge(int nowPercent, int maxPercent)
        {
            maxPercent = Mathf.Max(1, maxPercent);
            nowPercent = Mathf.Clamp(nowPercent, 0, maxPercent);

            float v01 = nowPercent / (float)maxPercent;

            if (fillImage != null)
                fillImage.fillAmount = v01;

            if (text != null)
                text.text = $"{nowPercent}%";
        }
    }
}