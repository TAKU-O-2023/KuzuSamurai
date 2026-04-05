using UnityEngine;
using UnityEngine.UI;
using KuzuSamurai.Data;
using KuzuSamurai.Combat;
using KuzuSamurai.Core;
using TMPro;
using PlayMode = KuzuSamurai.Combat.PlayMode;
using System.Collections;

namespace KuzuSamurai.UI
{
    public class StageSelectUI : MonoBehaviour
    {
        public StageConfig stage1;
        public StageConfig stage2;
        public StageConfig stage3;

        [Header("Buttons")]
        [SerializeField] Button play1Button;
        [SerializeField] Button play2Button;
        [SerializeField] Button play3Button;

        [Header("Lock Roots")]
        [SerializeField] GameObject longLockRoot;
        [SerializeField] GameObject endlessLockRoot;

        [Header("UI Texts - Short")]
        [SerializeField] TextMeshProUGUI shortKuzuPointsText;
        [SerializeField] TextMeshProUGUI shortProgressText;

        [Header("UI Texts - Long")]
        [SerializeField] TextMeshProUGUI longKuzuPointsText;
        [SerializeField] TextMeshProUGUI longProgressText;

        [Header("UI Texts - Endless")]
        [SerializeField] TextMeshProUGUI endlessKuzuPointsText;
        [SerializeField] TextMeshProUGUI endlessProgressText;

        [Header("Rank Texts")]
        [SerializeField] TextMeshProUGUI rankShortText;
        [SerializeField] TextMeshProUGUI rankLongText;
        [SerializeField] TextMeshProUGUI rankEndlessText;

        const string KEY_UNLOCK_LONG = "Unlocked_Long";
        const string KEY_UNLOCK_ENDLESS = "Unlocked_Endless";

        void Start()
        {
                CheckEndlessUnlock();

            ApplyMode(PlayMode.Short, shortKuzuPointsText, shortProgressText);
            ApplyMode(PlayMode.Long, longKuzuPointsText, longProgressText);
            ApplyMode(PlayMode.Endless, endlessKuzuPointsText, endlessProgressText);

            ApplyRank(stage1, PlayMode.Short, rankShortText);
            ApplyRank(stage2, PlayMode.Long, rankLongText);
            ApplyRank(stage3, PlayMode.Endless, rankEndlessText);

            RefreshUnlockUI();
            AdMobManager.Instance?.ShowBanner();

                StartCoroutine(TryRequestReview());

        }

        void RefreshUnlockUI()
        {
            bool longUnlocked = IsLongUnlocked();
            bool endlessUnlocked = IsEndlessUnlocked();

            if (play1Button != null) play1Button.interactable = true;
            if (play2Button != null) play2Button.interactable = longUnlocked;
            if (play3Button != null) play3Button.interactable = endlessUnlocked;

            if (longLockRoot != null) longLockRoot.SetActive(!longUnlocked);
            if (endlessLockRoot != null) endlessLockRoot.SetActive(!endlessUnlocked);
        }

        bool IsLongUnlocked()
        {
            return PlayerPrefs.GetInt(KEY_UNLOCK_LONG, 0) == 1;
        }

        bool IsEndlessUnlocked()
        {
            return PlayerPrefs.GetInt(KEY_UNLOCK_ENDLESS, 0) == 1;
        }

        void ApplyRank(StageConfig cfg, PlayMode mode, TextMeshProUGUI target)
        {
            if (target == null) return;

            int bestScore = PlayerPrefs.GetInt($"BestKuzuPoint_{mode}", 0);
            target.text = RankUtil.GetRank(bestScore, cfg);
        }

        void ApplyMode(PlayMode mode, TextMeshProUGUI scoreText, TextMeshProUGUI progText)
        {
            int bestScore = PlayerPrefs.GetInt($"BestKuzuPoint_{mode}", 0);
            int bestDefeat = PlayerPrefs.GetInt($"BestDefeatedOni_{mode}", 0);

            int max = ResultData.GetModeMaxOni(mode);
            string maxStr = (max < 0) ? "∞" : max.ToString();

            if (scoreText) scoreText.text = bestScore.ToString();
            if (progText) progText.text = bestDefeat.ToString();
        }

        public void Play1()
        {
    AdMobManager.Instance?.DestroyBanner();
            StageStore.Selected = stage1;
                StageStore.ContinueUsed = false;
            SceneFlow.LoadGame();
        }

        public void Play2()
        {
            if (!IsLongUnlocked()) return;

    AdMobManager.Instance?.DestroyBanner();
            StageStore.Selected = stage2;
                StageStore.ContinueUsed = false;
            SceneFlow.LoadGame();
        }

        public void Play3()
        {
            if (!IsEndlessUnlocked()) return;

    AdMobManager.Instance?.DestroyBanner();
            StageStore.Selected = stage3;
                StageStore.ContinueUsed = false;
            SceneFlow.LoadGame();
        }

        public void OnTitle()
        {
    AdMobManager.Instance?.DestroyBanner();
            SceneFlow.LoadTitle();
        }

        void CheckEndlessUnlock()
{
    int bestDefeat = PlayerPrefs.GetInt($"BestDefeatedOni_{PlayMode.Long}", 0);

    if (bestDefeat >= 30)
    {
        PlayerPrefs.SetInt(KEY_UNLOCK_ENDLESS, 1);
        PlayerPrefs.Save();
    }
}

IEnumerator TryRequestReview()
{
    if (PlayerPrefs.GetInt("REQUEST_REVIEW_ON_STAGESELECT", 0) != 1)
        yield break;

    // 画面表示直後すぎると不自然なので少し待つ
    yield return new WaitForSecondsRealtime(0.8f);

    yield return InAppReviewManager.RequestReview();

    PlayerPrefs.SetInt("REQUEST_REVIEW_ON_STAGESELECT", 0);
    PlayerPrefs.Save();
}

    }

    public static class StageStore
    {
        public static StageConfig Selected;
        public static bool RestartFromCheckpoint;
        public static int RestartEnemyIndex;

        public static int CarryKuzuPoint;
        public static float CarryMultiplier = 1f;
        public static int CarryGaugePercent;
        public static int CarryCombo;

            public static bool ContinueUsed;

    }

    
}