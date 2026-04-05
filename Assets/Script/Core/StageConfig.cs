using UnityEngine;
using KuzuSamurai.Combat;

namespace KuzuSamurai.Data
{
    [CreateAssetMenu(menuName = "KuzuSamurai/StageConfig")]
    public class StageConfig : ScriptableObject
    {

        public KuzuSamurai.Combat.PlayMode playMode;
        [Header("Basic")]
        public int stageId = 1;
        public string stageName = "Stage 1";
        public float timeLimitSec = 100f;

        [Header("Player")]
        public int playerMaxHp = 12;

        [Header("Scoring")]
        public float multiplierMax = 1.2f;

        [Header("Kuzu Musou")]
        public bool enableKuzuMusou = false;
        public MusouConfig musou;

        [Header("ShortMode Order")]
        public EnemyConfig[] enemyOrder; // ★12体分

        [Header("Rank Thresholds")]
public int rankSS = 120000; // 例
public int rankS  = 100000;
public int rankA  = 80000;
public int rankB  = 60000;
public int rankC  = 40000;
    }
}