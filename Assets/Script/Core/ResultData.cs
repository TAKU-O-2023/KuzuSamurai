// Assets/Script/Combat/ResultData.cs
namespace KuzuSamurai.Combat
{
    public enum PlayMode
    {
        Short,
        Long,
        Endless
    }

    public class ResultData
    {
        public static ResultData Last;

        public bool cleared;
        public string reason;
        public int stageId;
        public int kuzuPoint;
        public float maxMultiplier;
        public int bonusCount;
public int restartEnemyIndex;

        // 追加
        public PlayMode mode;
        public int defeatedOniCount;

public float currentMultiplier;
public int currentGaugePercent;
public int currentCombo;

        public static int GetModeMaxOni(PlayMode m)
        {
            switch (m)
            {
                case PlayMode.Short: return 12;
                case PlayMode.Long: return 36;
                case PlayMode.Endless: return -1; // 無限
                default: return -1;
            }
        }
    }
}