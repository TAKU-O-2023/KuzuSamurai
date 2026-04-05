using UnityEngine;

namespace KuzuSamurai.Audio
{
    public class SceneBGM : MonoBehaviour
    {
        [SerializeField] string bgmKey;
        [SerializeField] bool crossfade = true;

        void Start()
        {
            if (string.IsNullOrEmpty(bgmKey)) return;
            if (SoundManager.Instance == null) return;

            SoundManager.Instance.PlayBGM(bgmKey, loop: true, crossfade: crossfade);
        }
    }
}