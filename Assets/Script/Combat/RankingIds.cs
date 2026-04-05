using UnityEngine;

[CreateAssetMenu(menuName = "KuzuSamurai/RankingIds")]
public class RankingIds : ScriptableObject
{
    [Header("iOS Game Center Leaderboard IDs")]
    public string iosShortId;
    public string iosLongId;
    public string iosEndlessId;

    [Header("Android Google Play Leaderboard IDs")]
    public string androidShortId;
    public string androidLongId;
    public string androidEndlessId;

    public string GetId(RankingMode mode)
    {
#if UNITY_IOS
        switch (mode)
        {
            case RankingMode.Short: return iosShortId;
            case RankingMode.Long: return iosLongId;
            case RankingMode.Endless: return iosEndlessId;
            default: return iosShortId;
        }
#elif UNITY_ANDROID
        switch (mode)
        {
            case RankingMode.Short: return androidShortId;
            case RankingMode.Long: return androidLongId;
            case RankingMode.Endless: return androidEndlessId;
            default: return androidShortId;
        }
#else
        return "";
#endif
    }
}