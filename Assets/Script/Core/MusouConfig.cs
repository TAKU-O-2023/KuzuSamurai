using UnityEngine;

namespace KuzuSamurai.Data
{
    [CreateAssetMenu(menuName = "KuzuSamurai/MusouConfig")]
    public class MusouConfig : ScriptableObject
    {
        public float durationSec = 3f;
        public int maxHits = 10;

        [Header("Gauge")]
        public float gaugeCost = 1f;

        [Header("Gauge Window")]
        public float gaugeDurationSec = 0.35f;
        [Range(0f, 1f)] public float successFrom = 0.40f;
        [Range(0f, 1f)] public float successTo = 0.65f;

        [Header("Damage Per Success")]
        public int damagePerHit = 1;
        public int kuzuPointPerHit = 8;
        public float multiplierGainPerHit = 0.08f;
    }
}