// Assets/Script/Core/SettingUI.cs
using UnityEngine;
using UnityEngine.UI;
using KuzuSamurai.Audio; // SoundManager
using KuzuSamurai.Core;  // SceneFlow
using KuzuSamurai.Combat;  // SceneFlow

namespace KuzuSamurai.UI
{
    public class SettingUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] GameObject panelRoot; // SettingUI（このパネル自体）を入れる

        [Header("Sliders")]
        [SerializeField] Slider masterSlider;
        [SerializeField] Slider bgmSlider;
        [SerializeField] Slider seSlider;

        [Header("Preview")]
        [SerializeField] string previewSeKey = "UI_Click";

        [Header("Buttons")]
        [SerializeField] Button backToGameButton;     // ゲームに戻る
        [SerializeField] Button restartButton;        // リスタート
        [SerializeField] Button stageSelectButton;    // ステージセレクトへ

        bool _initDone;
        bool _isOpen;

        void Awake()
        {
            if (panelRoot != null) panelRoot.SetActive(false);

            // ボタン結線（InspectorでOnClick設定しててもOK どっちか片方で）
            if (backToGameButton != null) backToGameButton.onClick.AddListener(Close);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
            if (stageSelectButton != null) stageSelectButton.onClick.AddListener(OnStageSelect);
        }

        void Start()
        {
            // スライダー初期化
            var sm = SoundManager.Instance;
            if (sm != null)
            {
                if (masterSlider != null) masterSlider.SetValueWithoutNotify(sm.Master);
                if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(sm.Bgm);
                if (seSlider != null) seSlider.SetValueWithoutNotify(sm.Se);
            }

            if (masterSlider != null) masterSlider.onValueChanged.AddListener(OnMasterChanged);
            if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBgmChanged);
            if (seSlider != null) seSlider.onValueChanged.AddListener(OnSeChanged);

            _initDone = true;
        }

        void OnDestroy()
        {
            if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
            if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);
            if (seSlider != null) seSlider.onValueChanged.RemoveListener(OnSeChanged);

            if (backToGameButton != null) backToGameButton.onClick.RemoveListener(Close);
            if (restartButton != null) restartButton.onClick.RemoveListener(OnRestart);
            if (stageSelectButton != null) stageSelectButton.onClick.RemoveListener(OnStageSelect);
        }

        // =========================
        // Open / Close
        // =========================
        public void Toggle()
        {
            if (_isOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;

            if (panelRoot != null) panelRoot.SetActive(true);

            // ポーズ
            Time.timeScale = 0f;
        }

        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;

            if (panelRoot != null) panelRoot.SetActive(false);

            // ポーズ解除
            Time.timeScale = 1f;
        }

        // =========================
        // Slider callbacks
        // =========================
        void OnMasterChanged(float v)
        {
            var sm = SoundManager.Instance;
            if (sm == null) return;
            sm.SetMaster(v);
        }

        void OnBgmChanged(float v)
        {
            var sm = SoundManager.Instance;
            if (sm == null) return;
            sm.SetBgm(v);
        }

        void OnSeChanged(float v)
        {
            var sm = SoundManager.Instance;
            if (sm == null) return;

            sm.SetSe(v);

            if (_initDone)
                sm.PlaySE(previewSeKey);
        }

        // =========================
        // Buttons
        // =========================
        void OnRestart()
        {
            // 先にポーズ解除してから遷移
            Time.timeScale = 1f;
            _isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);

            // Gameへ戻す（いまの仕様に合わせて）
            SceneFlow.LoadGame();
        }

        void OnStageSelect()
        {
            Time.timeScale = 1f;
            _isOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);

            SceneFlow.LoadStageSelect();
        }
    }
}