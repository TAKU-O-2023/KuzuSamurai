using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using KuzuSamurai.Audio;
using KuzuSamurai.Core;

namespace KuzuSamurai.UI
{
    public class TitleUI : MonoBehaviour
    {
        [Header("Main")]
        [SerializeField] GameObject mainView;
        [SerializeField] GameObject overlayBlocker;

        [Header("Panels")]
        [SerializeField] GameObject statusPanel;
        [SerializeField] GameObject settingPanel;
        [SerializeField] GameObject tutorialPanel;

        [Header("Scene Names")]
        [SerializeField] string stageSelectSceneName = "StageSelect";
        [SerializeField] string openingSceneName = "OP";
        [SerializeField] string titleSceneName = "Title";

        [Header("Setting Sliders")]
        [SerializeField] Slider bgmSlider;
        [SerializeField] Slider seSlider;

        [Header("Preview SE")]
        [SerializeField] string previewSeKey = "UI_Click";

        bool _initialized;

        void Start()
        {
            CloseAllPanels();
            InitSettingSliders();
            SoundManager.Instance?.StopBGM(false);
AdMobManager.Instance?.DestroyBanner();
        }

        void OnDestroy()
        {
            if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);
            if (seSlider != null) seSlider.onValueChanged.RemoveListener(OnSeChanged);
        }

        void InitSettingSliders()
        {
            var sm = SoundManager.Instance;
            if (sm != null)
            {
                if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(sm.Bgm);
                if (seSlider != null) seSlider.SetValueWithoutNotify(sm.Se);
            }

            if (bgmSlider != null)
            {
                bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);
                bgmSlider.onValueChanged.AddListener(OnBgmChanged);
            }

            if (seSlider != null)
            {
                seSlider.onValueChanged.RemoveListener(OnSeChanged);
                seSlider.onValueChanged.AddListener(OnSeChanged);
            }

            _initialized = true;
        }

        public void OnStart()
        {
            if (PlayerPrefs.GetInt("OP_PLAYED", 0) == 0)
            {
                OpeningStore.ReturnSceneName = stageSelectSceneName;
                SceneManager.LoadScene(openingSceneName);
            }
            else
            {
                SceneManager.LoadScene(stageSelectSceneName);
            }
        }

        public void OnOpening()
        {
            OpeningStore.ReturnSceneName = titleSceneName;
            SceneManager.LoadScene(openingSceneName);
        }

        public void OnOpenStatus()
        {
            CloseAllPanels();
            if (overlayBlocker != null) overlayBlocker.SetActive(true);
            if (statusPanel != null) statusPanel.SetActive(true);
        }

        public void OnOpenSetting()
        {
            CloseAllPanels();
            if (overlayBlocker != null) overlayBlocker.SetActive(true);
            if (settingPanel != null) settingPanel.SetActive(true);
        }

        public void OnOpenTutorial()
        {
            CloseAllPanels();
            if (overlayBlocker != null) overlayBlocker.SetActive(true);
            if (tutorialPanel != null) tutorialPanel.SetActive(true);
        }

        public void OnOpenRanking()
        {
            if (RankingServiceManager.Instance == null || RankingServiceManager.Instance.Service == null)
            {
                Debug.LogWarning("Ranking service not found.");
                return;
            }

            if (!RankingServiceManager.Instance.Service.IsAuthenticated)
            {
                Debug.LogWarning("Ranking service not authenticated yet.");
                return;
            }

            // ランキングボタンは1つだけ
            // 代表として Short を渡してネイティブUIを開く
            RankingServiceManager.Instance.Service.ShowLeaderboardUI(RankingMode.Short);
        }

        public void OnClosePanels()
        {
            CloseAllPanels();
        }

        void CloseAllPanels()
        {
            if (overlayBlocker != null) overlayBlocker.SetActive(false);
            if (statusPanel != null) statusPanel.SetActive(false);
            if (settingPanel != null) settingPanel.SetActive(false);
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
        }

        void OnBgmChanged(float value)
        {
            if (SoundManager.Instance == null) return;
            SoundManager.Instance.SetBgm(value);
        }

        void OnSeChanged(float value)
        {
            if (SoundManager.Instance == null) return;

            SoundManager.Instance.SetSe(value);

            if (_initialized)
                SoundManager.Instance.PlaySE(previewSeKey);
        }
    }
}