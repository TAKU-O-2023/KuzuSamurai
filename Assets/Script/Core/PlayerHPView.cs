using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KuzuSamurai.UI
{
    public class PlayerHPView : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] TextMeshProUGUI hpText;

        [Header("Gauge")]
        [SerializeField] Image redFillImage; // 赤のImage（Image Type = Filled）

        public void SetHP(int hp, int maxHp)
        {
            maxHp = Mathf.Max(1, maxHp);
            hp = Mathf.Clamp(hp, 0, maxHp);

            // テキスト
            if (hpText != null)
                hpText.text = $"{hp}";

            if (redFillImage == null) return;

            float hp01 = hp / (float)maxHp;

            // 減った分だけ赤を表示
            // HP100% → 赤0
            // HP0% → 赤1
            float red01 = 1f - hp01;

            redFillImage.type = Image.Type.Filled;
            redFillImage.fillMethod = Image.FillMethod.Vertical;
            redFillImage.fillOrigin = (int)Image.OriginVertical.Top;
            redFillImage.fillAmount = red01;
        }
    }
}