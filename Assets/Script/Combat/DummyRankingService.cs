using System;
using UnityEngine;

public class DummyRankingService : MonoBehaviour, IRankingService
{
    RankingIds rankingIds;

    public bool IsAuthenticated { get; private set; }

    public void SetRankingIds(RankingIds ids)
    {
        rankingIds = ids;
    }

    public void Initialize()
    {
        IsAuthenticated = true;
    }

    public void Authenticate(Action<bool> onDone)
    {
        IsAuthenticated = true;
        Debug.Log("Dummy auth success");
        onDone?.Invoke(true);
    }

    public void SubmitScore(RankingMode mode, long score, Action<bool> onDone = null)
    {
        Debug.Log($"Dummy SubmitScore: {mode} / {score}");
        onDone?.Invoke(true);
    }

    public void ShowLeaderboardUI(RankingMode mode)
    {
        Debug.Log($"Dummy ShowLeaderboardUI: {mode}");
    }
}