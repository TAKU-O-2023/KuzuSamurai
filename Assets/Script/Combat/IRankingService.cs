public enum RankingMode
{
    Short,
    Long,
    Endless
}

public interface IRankingService
{
    bool IsAuthenticated { get; }

    void SetRankingIds(RankingIds ids);
    void Initialize();
    void Authenticate(System.Action<bool> onDone);
    void SubmitScore(RankingMode mode, long score, System.Action<bool> onDone = null);
    void ShowLeaderboardUI(RankingMode mode);
}