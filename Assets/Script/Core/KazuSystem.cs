using UnityEngine;

namespace KuzuSamurai.Core
{
    public class KuzuSystem : MonoBehaviour
    {
        public int KuzuPoint { get; private set; }
        public int BonusCount { get; private set; } = 0;

        [Header("Gauge")]
        [SerializeField] int gaugeMaxPercent = 1000; // 1000%で満タン
        public int GaugePercent { get; private set; } = 0;

        public float KuzuGauge01 => Mathf.Clamp01(GaugePercent / (float)Mathf.Max(1, gaugeMaxPercent));
        public int GaugeMaxPercent => Mathf.Max(1, gaugeMaxPercent);

        public void Setup()
        {
            ResetAll();
        }

        public void ResetAll()
        {
            KuzuPoint = 0;
            BonusCount = 0;
            GaugePercent = 0;
        }

        public void AddKuzu(int addPoint)
        {
            KuzuPoint += Mathf.Max(0, addPoint);
        }

        public void AddRawKuzu(int point)
        {
            KuzuPoint += Mathf.Max(0, point);
        }

        public void AddBonus(int bonus)
        {
            KuzuPoint += Mathf.Max(0, bonus);
            BonusCount += 1;
        }

        public void AddGaugePercent(int percent)
        {
            percent = Mathf.Max(0, percent);
            GaugePercent = Mathf.Clamp(GaugePercent + percent, 0, GaugeMaxPercent);
        }

        public void GainGauge(float gain01)
        {
            int addPercent = Mathf.RoundToInt(GaugeMaxPercent * Mathf.Max(0f, gain01));
            AddGaugePercent(addPercent);
        }

        public bool CanMusou()
        {
            return GaugePercent >= GaugeMaxPercent;
        }

        public void ConsumeGauge(float cost01)
        {
            int costPercent = Mathf.RoundToInt(GaugeMaxPercent * Mathf.Max(0f, cost01));
            ConsumeGaugePercent(costPercent);
        }

        public void ConsumeGaugePercent(int costPercent)
        {
            costPercent = Mathf.Max(0, costPercent);
            GaugePercent = Mathf.Clamp(GaugePercent - costPercent, 0, GaugeMaxPercent);
        }

        public void ResetGauge()
        {
            GaugePercent = 0;
        }

        public void RestoreState(int kuzuPoint, int gaugePercent)
        {
            KuzuPoint = Mathf.Max(0, kuzuPoint);
            GaugePercent = Mathf.Clamp(gaugePercent, 0, GaugeMaxPercent);
        }
    }
}