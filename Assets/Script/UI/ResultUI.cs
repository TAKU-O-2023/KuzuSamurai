using System.Collections;
using UnityEngine;
using TMPro;
using KuzuSamurai.Combat;
using KuzuSamurai.Core;
using KuzuSamurai.Data;
using UnityEngine.UI;


namespace KuzuSamurai.UI
{
    public class ResultUI : MonoBehaviour
    {
        [Header("Mode")]
        [SerializeField] TextMeshProUGUI modeText;

        [Header("Progress")]
        [SerializeField] TextMeshProUGUI progressText;
        [SerializeField] TextMeshProUGUI progressFixText;

        [Header("Shilette")]
        [SerializeField] TextMeshProUGUI shiletteMaxText;

        [Header("Points")]
        [SerializeField] TextMeshProUGUI kuzuPointText;
        [SerializeField] TextMeshProUGUI kuzuPointBestText;

        [Header("Rank")]
        [SerializeField] TextMeshProUGUI rankText;

        [Header("Result Characters")]
        [SerializeField] GameObject playerWin;
        [SerializeField] GameObject playerLose;
        [SerializeField] GameObject oniWin;
        [SerializeField] GameObject oniLose;

[Header("Continue Ad Panel")]
[SerializeField] GameObject adPanel;
[SerializeField] Button yesButton;
[SerializeField] TextMeshProUGUI adStatusText;

[Header("Buttons")]
[SerializeField] Button continueButton;
        bool scoreUploaded = false;

[Header("Continue State")]
[SerializeField] GameObject continueUsedView;

        void Start()
        {
            AdMobManager.Instance?.ShowBanner();
            var r = ResultData.Last;
            bool cleared = (r != null && r.cleared);

            if (playerWin != null) playerWin.SetActive(cleared);
            if (oniLose != null) oniLose.SetActive(cleared);
            if (playerLose != null) playerLose.SetActive(!cleared);
            if (oniWin != null) oniWin.SetActive(!cleared);
if (adPanel != null) adPanel.SetActive(false);

if (continueButton != null)
{
    continueButton.interactable = !StageStore.ContinueUsed;
}

if (continueUsedView != null)
    continueUsedView.SetActive(StageStore.ContinueUsed);
    
            if (r == null)
            {
                ApplyTextsFallback();
                return;
            }

            StageConfig cfg = StageStore.Selected;

            if (rankText) rankText.text = ""; // RankUtilが未作成なら一旦空でOK
            // if (rankText) rankText.text = RankUtil.GetRank(r.kuzuPoint, cfg);

            if (modeText) modeText.text = ModeToJa(r.mode);

            int max = ResultData.GetModeMaxOni(r.mode);
            if (progressText) progressText.text = r.defeatedOniCount.ToString();

            string maxStr = (max < 0) ? "∞" : max.ToString();
            if (progressFixText) progressFixText.text = "/" + maxStr;
            if (shiletteMaxText) shiletteMaxText.text = maxStr;

            if (kuzuPointText) kuzuPointText.text = r.kuzuPoint.ToString();

            int best = LoadBest(r.mode);
            if (r.kuzuPoint > best)
            {
                best = r.kuzuPoint;
                SaveBest(r.mode, best);
            }

            if (kuzuPointBestText) kuzuPointBestText.text = best.ToString();

            StartCoroutine(UploadScoreWhenReady(r.mode, r.kuzuPoint));
        }

        void ApplyTextsFallback()
        {
            if (modeText) modeText.text = "";
            if (progressText) progressText.text = "0";
            if (progressFixText) progressFixText.text = "";
            if (shiletteMaxText) shiletteMaxText.text = "";
            if (kuzuPointText) kuzuPointText.text = "0";
            if (kuzuPointBestText) kuzuPointBestText.text = "0";
            if (rankText) rankText.text = "";
        }

        static string ModeToJa(KuzuSamurai.Combat.PlayMode m)
        {
            switch (m)
            {
                case KuzuSamurai.Combat.PlayMode.Short: return "ShortMode";
                case KuzuSamurai.Combat.PlayMode.Long: return "LongMode";
                case KuzuSamurai.Combat.PlayMode.Endless: return "EndlessMode";
                default: return "モード不明";
            }
        }

        static string BestKey(KuzuSamurai.Combat.PlayMode m)
        {
            return $"BestKuzuPoint_{m}";
        }

        static int LoadBest(KuzuSamurai.Combat.PlayMode m)
        {
            return PlayerPrefs.GetInt(BestKey(m), 0);
        }

        static void SaveBest(KuzuSamurai.Combat.PlayMode m, int v)
        {
            PlayerPrefs.SetInt(BestKey(m), v);
            PlayerPrefs.Save();
        }

        RankingMode ConvertMode(KuzuSamurai.Combat.PlayMode mode)
        {
            switch (mode)
            {
                case KuzuSamurai.Combat.PlayMode.Short:
                    return RankingMode.Short;
                case KuzuSamurai.Combat.PlayMode.Long:
                    return RankingMode.Long;
                case KuzuSamurai.Combat.PlayMode.Endless:
                    return RankingMode.Endless;
                default:
                    return RankingMode.Short;
            }
        }

        IEnumerator UploadScoreWhenReady(KuzuSamurai.Combat.PlayMode mode, int score)
        {
            float timeout = 5f;
            float elapsed = 0f;

            while (RankingServiceManager.Instance == null ||
                   RankingServiceManager.Instance.Service == null ||
                   !RankingServiceManager.Instance.Service.IsAuthenticated)
            {
                elapsed += Time.unscaledDeltaTime;

                if (elapsed >= timeout)
                {
                    Debug.LogWarning("Ranking service auth not ready. Score upload skipped.");
                    yield break;
                }

                yield return null;
            }

            if (scoreUploaded) yield break;

            RankingServiceManager.Instance.Service.SubmitScore(
                ConvertMode(mode),
                score,
                success => Debug.Log("SubmitScore result: " + success)
            );

            scoreUploaded = true;
        }

        public void OnOpenPlatformLeaderboardShort()
        {
            RankingServiceManager.Instance?.Service?.ShowLeaderboardUI(RankingMode.Short);
        }

        public void OnOpenPlatformLeaderboardLong()
        {
            RankingServiceManager.Instance?.Service?.ShowLeaderboardUI(RankingMode.Long);
        }

        public void OnOpenPlatformLeaderboardEndless()
        {
            RankingServiceManager.Instance?.Service?.ShowLeaderboardUI(RankingMode.Endless);
        }

        public void OnBack()
{
    if (AdMobManager.Instance == null)
    {
        SceneFlow.LoadStageSelect();
        return;
    }

    bool shouldShow = AdFlowCounter.ShouldShowInterstitialOnResultBack();

    if (shouldShow)
    {
AdMobManager.Instance.DestroyBanner();
        AdMobManager.Instance.ShowInterstitial(() =>
        {
            SceneFlow.LoadStageSelect();
        });
    }
    else
    {
        SceneFlow.LoadStageSelect();
    }
}

        public void OnRestart()
        {
            Time.timeScale = 1f;

    if (StageStore.Selected == null)
    {
        SceneFlow.LoadStageSelect();
        return;
    }

    StageStore.RestartFromCheckpoint = false;
    StageStore.RestartEnemyIndex = 0;

    StageStore.CarryKuzuPoint = 0;
    StageStore.CarryMultiplier = 1f;
    StageStore.CarryGaugePercent = 0;
    StageStore.CarryCombo = 0;
    StageStore.ContinueUsed = false;

    SceneFlow.LoadGame();
        }

        public void OnContinue()
{
    Time.timeScale = 1f;

    var r = ResultData.Last;
    if (StageStore.Selected == null || r == null)
    {
        SceneFlow.LoadStageSelect();
        return;
    }

    StageStore.RestartFromCheckpoint = true;
    StageStore.RestartEnemyIndex = r.restartEnemyIndex;

    StageStore.CarryKuzuPoint = r.kuzuPoint;
    StageStore.CarryMultiplier = r.currentMultiplier;
    StageStore.CarryGaugePercent = r.currentGaugePercent;
    StageStore.CarryCombo = r.currentCombo;
    StageStore.ContinueUsed = true;

    SceneFlow.LoadGame();
}

        public void OnContinueWithRewardAd()
{
        if (StageStore.ContinueUsed)
    {
        Debug.Log("Continue already used in this run.");
        return;
    }

    if (adPanel != null)
        adPanel.SetActive(true);

    UpdateAdUI();
}

public void OnContinueAdYes()
{
    if (AdMobManager.Instance == null)
    {
        Debug.LogWarning("AdMobManager not found. Continue normally.");
        if (adPanel != null) adPanel.SetActive(false);
        OnContinue();
        return;
    }

    if (!AdMobManager.Instance.IsRewardedReady)
    {
        Debug.LogWarning("Rewarded ad is not ready.");
        return;
    }

    bool rewardEarned = false;

    AdMobManager.Instance.ShowRewarded(
        onRewardEarned: () =>
        {
            Debug.Log("Reward earned.");
            rewardEarned = true;
        },
        onClosed: () =>
        {
            Debug.Log("Reward ad closed.");

            if (adPanel != null)
                adPanel.SetActive(false);

            if (rewardEarned)
            {
                OnContinue();
            }
        }
    );
}

public void OnContinueAdNo()
{
    if (adPanel != null)
        adPanel.SetActive(false);
}

public void OnContinueAdClose()
{
    if (adPanel != null)
        adPanel.SetActive(false);
}

void UpdateAdUI()
{
    bool ready = AdMobManager.Instance != null && AdMobManager.Instance.IsRewardedReady;

    if (yesButton != null)
        yesButton.interactable = ready;

    if (adStatusText != null)
    {
        if (ready)
        {
            adStatusText.text = ""; // 何も表示しない
        }
        else
        {
adStatusText.text = "広告の準備中です\nLoading ads...";        }
    }
}

    }
}