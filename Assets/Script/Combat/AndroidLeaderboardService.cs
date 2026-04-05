#if UNITY_ANDROID
using System;
using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class AndroidLeaderboardService : MonoBehaviour, IRankingService
{
    [SerializeField] RankingIds rankingIds;

    public bool IsAuthenticated { get; private set; }

    public void Initialize()
    {
        PlayGamesPlatform.Activate();
    }

    public void Authenticate(Action<bool> onDone)
    {
        PlayGamesPlatform.Instance.Authenticate(status =>
        {
            IsAuthenticated = status == SignInStatus.Success;
            Debug.Log("Google Play auth: " + status);
            onDone?.Invoke(IsAuthenticated);
        });
    }

    public void SubmitScore(RankingMode mode, long score, Action<bool> onDone = null)
    {
        if (!IsAuthenticated)
        {
            onDone?.Invoke(false);
            return;
        }

        string leaderboardId = rankingIds.GetId(mode);
        if (string.IsNullOrEmpty(leaderboardId))
        {
            Debug.LogWarning("Google Play leaderboard id is empty.");
            onDone?.Invoke(false);
            return;
        }

        Social.ReportScore(score, leaderboardId, success =>
        {
            Debug.Log($"Google Play score submit: {leaderboardId} / {score} / success={success}");
            onDone?.Invoke(success);
        });
    }

    public void ShowLeaderboardUI(RankingMode mode)
    {
        if (!IsAuthenticated)
        {
            Debug.LogWarning("Not authenticated.");
            return;
        }

        string leaderboardId = rankingIds.GetId(mode);
        if (string.IsNullOrEmpty(leaderboardId))
        {
            Debug.LogWarning("Google Play leaderboard id is empty.");
            return;
        }

        PlayGamesPlatform.Instance.ShowLeaderboardUI(leaderboardId);
    }

    public void SetRankingIds(RankingIds ids)
{
    rankingIds = ids;
}
}
#endif