using KuzuSamurai.Data;

namespace KuzuSamurai.Core
{
    public static class RankUtil
    {
        public static string GetRank(int score, StageConfig cfg)
        {
            if (cfg == null) return "C";

            if (score >= cfg.rankSS) return "SS";
            if (score >= cfg.rankS)  return "S";
            if (score >= cfg.rankA)  return "A";
            if (score >= cfg.rankB)  return "B";
            return "C";
        }
    }
}