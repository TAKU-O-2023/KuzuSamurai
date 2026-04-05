using UnityEngine;
using KuzuSamurai.Data;
using KuzuSamurai.UI;

namespace KuzuSamurai.Combat
{
    public class GameEntry : MonoBehaviour
    {
        [SerializeField] StageManager stageManager;
        [SerializeField] TimingGaugeService gaugeService;
        [SerializeField] Canvas uiCanvas;

        void Start()
        {
            var cfg = StageStore.Selected;
            if (cfg == null)
            {
                Debug.LogError("StageConfig not selected");
                return;
            }

            gaugeService.Setup(Camera.main, uiCanvas);
            stageManager.StartStage(cfg);
        }
    }
}