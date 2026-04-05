using UnityEngine;
using System.Collections;

namespace KuzuSamurai.Audio
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [Header("Library")]
        [SerializeField] SoundLibrary library;

        [Header("Sources")]
        [SerializeField] AudioSource bgmSource;
        [SerializeField] AudioSource[] seSources = new AudioSource[3];

        [Header("Crossfade")]
        [SerializeField] float crossfadeSec = 0.25f;

        [Header("Default Volumes")]
        [Range(0f, 1f)] [SerializeField] float defaultMaster = 1f;
        [Range(0f, 1f)] [SerializeField] float defaultBgm = 1f;
        [Range(0f, 1f)] [SerializeField] float defaultSe = 1f;

        const string KEY_MASTER = "SM_Master";
        const string KEY_BGM = "SM_Bgm";
        const string KEY_SE = "SM_Se";

        float masterVol = 1f;
        float bgmVol = 1f;
        float seVol = 1f;

        Coroutine _bgmRoutine;
        int _seIndex;

        string _currentBgmKey;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            EnsureSources();
            LoadVolumes();
            ApplyVolumes();
        }

        void EnsureSources()
        {
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }

            if (seSources == null || seSources.Length == 0)
                seSources = new AudioSource[3];

            for (int i = 0; i < seSources.Length; i++)
            {
                if (seSources[i] != null) continue;

                var go = new GameObject($"SESource_{i}");
                go.transform.SetParent(transform);
                var a = go.AddComponent<AudioSource>();
                a.loop = false;
                a.playOnAwake = false;
                seSources[i] = a;
            }
        }

        // ----------------
        // Volume
        // ----------------
        public float Master => masterVol;
        public float Bgm => bgmVol;
        public float Se => seVol;

        public void SetMaster(float v)
        {
            masterVol = Mathf.Clamp01(v);
            SaveVolumes();
            ApplyVolumes();
        }

        public void SetBgm(float v)
        {
            bgmVol = Mathf.Clamp01(v);
            SaveVolumes();
            ApplyVolumes();
        }

        public void SetSe(float v)
        {
            seVol = Mathf.Clamp01(v);
            SaveVolumes();
            ApplyVolumes();
        }

        void ApplyVolumes()
        {
            if (bgmSource != null) bgmSource.volume = masterVol * bgmVol;

            if (seSources != null)
            {
                float v = masterVol * seVol;
                for (int i = 0; i < seSources.Length; i++)
                    if (seSources[i] != null) seSources[i].volume = v;
            }
        }

        void LoadVolumes()
        {
            masterVol = PlayerPrefs.GetFloat(KEY_MASTER, defaultMaster);
            bgmVol = PlayerPrefs.GetFloat(KEY_BGM, defaultBgm);
            seVol = PlayerPrefs.GetFloat(KEY_SE, defaultSe);
        }

        void SaveVolumes()
        {
            PlayerPrefs.SetFloat(KEY_MASTER, masterVol);
            PlayerPrefs.SetFloat(KEY_BGM, bgmVol);
            PlayerPrefs.SetFloat(KEY_SE, seVol);
            PlayerPrefs.Save();
        }

        // ----------------
        // BGM
        // ----------------
        public void PlayBGM(string bgmKey, bool loop = true, bool crossfade = true)
        {
            if (library == null) return;
            if (string.IsNullOrEmpty(bgmKey)) return;

            if (_currentBgmKey == bgmKey && bgmSource != null && bgmSource.isPlaying)
                return;

            var clip = library.GetBGM(bgmKey);
            if (clip == null) return;

            _currentBgmKey = bgmKey;

            if (bgmSource == null) EnsureSources();
            bgmSource.loop = loop;

            if (!crossfade || !bgmSource.isPlaying)
            {
                if (_bgmRoutine != null) StopCoroutine(_bgmRoutine);
                bgmSource.clip = clip;
                bgmSource.Play();
                ApplyVolumes();
                return;
            }

            if (_bgmRoutine != null) StopCoroutine(_bgmRoutine);
            _bgmRoutine = StartCoroutine(CrossfadeRoutine(clip));
        }

        public void StopBGM(bool fade = true)
        {
            if (bgmSource == null) return;

            _currentBgmKey = null;

            if (!fade)
            {
                if (_bgmRoutine != null) StopCoroutine(_bgmRoutine);
                bgmSource.Stop();
                return;
            }

            if (_bgmRoutine != null) StopCoroutine(_bgmRoutine);
            _bgmRoutine = StartCoroutine(FadeOutStopRoutine());
        }

        IEnumerator CrossfadeRoutine(AudioClip next)
        {
            float startVol = bgmSource.volume;

            float t = 0f;
            while (t < crossfadeSec)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / crossfadeSec);
                bgmSource.volume = Mathf.Lerp(startVol, 0f, k);
                yield return null;
            }

            bgmSource.Stop();
            bgmSource.clip = next;
            bgmSource.Play();

            ApplyVolumes();
            float target = bgmSource.volume;

            bgmSource.volume = 0f;
            t = 0f;
            while (t < crossfadeSec)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / crossfadeSec);
                bgmSource.volume = Mathf.Lerp(0f, target, k);
                yield return null;
            }

            bgmSource.volume = target;
            _bgmRoutine = null;
        }

        IEnumerator FadeOutStopRoutine()
        {
            float startVol = bgmSource.volume;

            float t = 0f;
            while (t < crossfadeSec)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / crossfadeSec);
                bgmSource.volume = Mathf.Lerp(startVol, 0f, k);
                yield return null;
            }

            bgmSource.Stop();
            ApplyVolumes();
            _bgmRoutine = null;
        }

        // ----------------
        // SE
        // ----------------
        public void PlaySE(string seKey, float volumeMul = 1f)
        {
            if (library == null) return;
            if (string.IsNullOrEmpty(seKey)) return;

            var clip = library.GetSE(seKey);
            if (clip == null) return;

            PlaySE(clip, volumeMul);
        }

        public void PlaySE(AudioClip clip, float volumeMul = 1f)
        {
            if (clip == null) return;
            EnsureSources();

            var src = GetNextSeSource();
            src.PlayOneShot(clip, Mathf.Clamp01(volumeMul));
        }

        AudioSource GetNextSeSource()
        {
            if (seSources == null || seSources.Length == 0)
            {
                seSources = new AudioSource[3];
                EnsureSources();
            }

            for (int i = 0; i < seSources.Length; i++)
            {
                int idx = (_seIndex + i) % seSources.Length;
                var s = seSources[idx];
                if (s != null && !s.isPlaying)
                {
                    _seIndex = (idx + 1) % seSources.Length;
                    return s;
                }
            }

            var forced = seSources[_seIndex % seSources.Length];
            _seIndex = (_seIndex + 1) % seSources.Length;
            return forced;
        }
    }
}