#if UNITY_IOS
using System;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class IOSGameCenterRankingService : MonoBehaviour, IRankingService
{
    RankingIds rankingIds;

    public bool IsAuthenticated { get; private set; }

    public void SetRankingIds(RankingIds ids)
    {
        rankingIds = ids;
    }

    public void Initialize()
    {
        Debug.Log("iOS Game Center Initialize");
    }

    public void Authenticate(Action<bool> onDone)
    {
        Social.localUser.Authenticate(success =>
        {
            IsAuthenticated = success;
            Debug.Log("Game Center auth: " + success);
            onDone?.Invoke(success);
        });
    }

    public void SubmitScore(RankingMode mode, long score, Action<bool> onDone = null)
    {
        if (!IsAuthenticated)
        {
            onDone?.Invoke(false);
            return;
        }

        string leaderboardId = rankingIds != null ? rankingIds.GetId(mode) : "";
        if (string.IsNullOrEmpty(leaderboardId))
        {
            Debug.LogWarning("Game Center leaderboard id is empty.");
            onDone?.Invoke(false);
            return;
        }

        Social.ReportScore(score, leaderboardId, success =>
        {
            Debug.Log($"Game Center Submit: {leaderboardId} / {score} / {success}");
            onDone?.Invoke(success);
        });
    }

    public void ShowLeaderboardUI(RankingMode mode)
    {
        Social.ShowLeaderboardUI();
    }
}
#endif