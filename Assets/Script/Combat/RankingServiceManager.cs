using UnityEngine;

public class RankingServiceManager : MonoBehaviour
{
    public static RankingServiceManager Instance { get; private set; }

    [SerializeField] RankingIds rankingIds;

    IRankingService service;
    public IRankingService Service => service;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

#if UNITY_IOS
        service = gameObject.AddComponent<IOSGameCenterRankingService>();
#elif UNITY_ANDROID
        service = gameObject.AddComponent<AndroidLeaderboardService>();
#else
        service = gameObject.AddComponent<DummyRankingService>();
#endif

        service.SetRankingIds(rankingIds);
        service.Initialize();
    }

    void Start()
    {
        service.Authenticate(success =>
        {
            Debug.Log("Ranking auth result: " + success);
        });
    }
}