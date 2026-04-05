// Assets/Script/Data/EnemyConfig.cs
using UnityEngine;

namespace KuzuSamurai.Data
{
    [CreateAssetMenu(menuName = "KuzuSamurai/EnemyConfig")]
    public class EnemyConfig : ScriptableObject
    {
                [Header("Record")]
        public int enemyId = 1;
        
        [Header("Basic")]
        public string enemyName = "Enemy";
        public int maxHp = 10;

        [Header("AI Timing")]
        public float windupSec = 0.6f;
        public float attackSec = 0.2f;
        public float recoverSec = 0.8f;

        [Header("Damage")]
        public int damageToPlayer = 1;

        [Header("Scoring")]
        public int baseKuzuPoint = 500;

        [Header("Gauge")]
        public float gaugeDurationSec = 0.7f;

        [Range(0f, 1f)]
        public float successCenter = 0.65f;

        [Range(0.01f, 1f)]
        public float successWidth = 0.30f;

 [Range(0f, 0.5f)]
public float gracePercent = 0.1f;

        public AnimatorOverrideController animatorOverride;

        public void GetSuccessRange(out float from01, out float to01)
        {
            float half = successWidth * 0.5f;
            from01 = Mathf.Clamp01(successCenter - half);
            to01   = Mathf.Clamp01(successCenter + half);

            // 念のため順序保証
            if (from01 > to01)
            {
                float t = from01;
                from01 = to01;
                to01 = t;
            }
        }
    }
}