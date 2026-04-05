using UnityEngine;
using UnityEngine.UI;

namespace KuzuSamurai.Audio
{
    public class SoundSettingsUI : MonoBehaviour
    {
        [Header("Sliders")]
        [SerializeField] Slider masterSlider;
        [SerializeField] Slider bgmSlider;
        [SerializeField] Slider seSlider;

        [Header("Preview")]
        [SerializeField] string previewSeKey = "UI_Click";

        bool _initDone;

        void Start()
        {
            var sm = SoundManager.Instance;
            if (sm == null) return;

            if (masterSlider != null) masterSlider.SetValueWithoutNotify(sm.Master);
            if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(sm.Bgm);
            if (seSlider != null) seSlider.SetValueWithoutNotify(sm.Se);

            if (masterSlider != null) masterSlider.onValueChanged.AddListener(OnMasterChanged);
            if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBgmChanged);
            if (seSlider != null) seSlider.onValueChanged.AddListener(OnSeChanged);

            _initDone = true;
            SoundManager.Instance?.StopBGM(false);
        }

        void OnDestroy()
        {
            if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
            if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);
            if (seSlider != null) seSlider.onValueChanged.RemoveListener(OnSeChanged);
        }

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
    }
}