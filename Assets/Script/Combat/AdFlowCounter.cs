using UnityEngine;

public static class AdFlowCounter
{
    const string ResultBackCountKey = "Ad_ResultBackCount";

    public static bool ShouldShowInterstitialOnResultBack()
    {
        int count = PlayerPrefs.GetInt(ResultBackCountKey, 0);
        count++;
        PlayerPrefs.SetInt(ResultBackCountKey, count);
        PlayerPrefs.Save();

        return count % 3 == 0;
    }

    public static void ResetCounters()
    {
        PlayerPrefs.DeleteKey(ResultBackCountKey);
        PlayerPrefs.Save();
    }
}