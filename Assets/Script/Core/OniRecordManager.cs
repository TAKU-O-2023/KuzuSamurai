// Assets/Script/Data/OniRecordManager.cs
using System;
using UnityEngine;

namespace KuzuSamurai.Data
{
    [Serializable]
    public class OniRecord
    {
        public int enemyId;
        public int defeatCount;
        public int bestScore;
        public int bestPercent;
        public bool discovered;
        public bool defeated;
    }

    public static class OniRecordManager
    {
        static string DefeatKey(int id) => $"OniRecord_Defeat_{id}";
        static string BestScoreKey(int id) => $"OniRecord_BestScore_{id}";
        static string BestPercentKey(int id) => $"OniRecord_BestPercent_{id}";
        static string DiscoverKey(int id) => $"OniRecord_Discovered_{id}";
        static string DefeatedKey(int id) => $"OniRecord_Defeated_{id}";

        public static OniRecord Load(int enemyId)
        {
            return new OniRecord
            {
                enemyId = enemyId,
                defeatCount = PlayerPrefs.GetInt(DefeatKey(enemyId), 0),
                bestScore = PlayerPrefs.GetInt(BestScoreKey(enemyId), 0),
                bestPercent = PlayerPrefs.GetInt(BestPercentKey(enemyId), 0),
                discovered = PlayerPrefs.GetInt(DiscoverKey(enemyId), 0) == 1,
                defeated = PlayerPrefs.GetInt(DefeatedKey(enemyId), 0) == 1
            };
        }

        public static void MarkDiscovered(int enemyId)
        {
            PlayerPrefs.SetInt(DiscoverKey(enemyId), 1);
            PlayerPrefs.Save();
        }

        public static void AddDefeat(int enemyId, int score, int percent)
        {
            int defeat = PlayerPrefs.GetInt(DefeatKey(enemyId), 0);
            defeat++;
            PlayerPrefs.SetInt(DefeatKey(enemyId), defeat);

            int bestScore = PlayerPrefs.GetInt(BestScoreKey(enemyId), 0);
            if (score > bestScore)
                PlayerPrefs.SetInt(BestScoreKey(enemyId), score);

            int bestPercent = PlayerPrefs.GetInt(BestPercentKey(enemyId), 0);
            if (percent > bestPercent)
                PlayerPrefs.SetInt(BestPercentKey(enemyId), percent);

            PlayerPrefs.SetInt(DiscoverKey(enemyId), 1);
            PlayerPrefs.SetInt(DefeatedKey(enemyId), 1);

            PlayerPrefs.Save();
        }
    }
}