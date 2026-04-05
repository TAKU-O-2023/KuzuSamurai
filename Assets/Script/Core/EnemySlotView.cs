using TMPro;
using UnityEngine;
using UnityEngine.UI;
using KuzuSamurai.Data;

namespace KuzuSamurai.UI
{
    public class EnemySlotView : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] EnemyConfig enemyConfig;

        [Header("UI")]
        [SerializeField] Image icon;
        [SerializeField] GameObject lockRoot;

        [SerializeField] TextMeshProUGUI oniNameText;
        [SerializeField] TextMeshProUGUI gekihaNumText;
        [SerializeField] TextMeshProUGUI scoreNumText;
        [SerializeField] TextMeshProUGUI scorePercentageText;

        public void Refresh()
        {
            if (enemyConfig == null) return;

            var record = OniRecordManager.Load(enemyConfig.enemyId);
            bool unlocked = record.defeated;

            // --- Lock表示 ---
            if (lockRoot != null)
                lockRoot.SetActive(!unlocked);

            // --- 名前 ---
            if (oniNameText != null)
                oniNameText.text = unlocked ? enemyConfig.enemyName : "???";

            // --- 撃破数 ---
            if (gekihaNumText != null)
                gekihaNumText.text = unlocked ? record.defeatCount.ToString() : "---";

            // --- スコア ---
            if (scoreNumText != null)
                scoreNumText.text = unlocked ? record.bestScore.ToString() : "---";

            // --- パーセント ---
            if (scorePercentageText != null)
                scorePercentageText.text = unlocked ? $"{record.bestPercent}%" : "---";
        }
    }
}