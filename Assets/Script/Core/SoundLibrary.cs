using System;
using System.Collections.Generic;
using UnityEngine;

namespace KuzuSamurai.Audio
{
    [CreateAssetMenu(menuName = "KuzuSamurai/Audio/SoundLibrary", fileName = "SoundLibrary")]
    public class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string key;
            public AudioClip clip;
        }

        [Header("BGM")]
        public List<Entry> bgm = new();

        [Header("SE")]
        public List<Entry> se = new();

        Dictionary<string, AudioClip> _bgmMap;
        Dictionary<string, AudioClip> _seMap;

        void BuildIfNeeded()
        {
            if (_bgmMap != null && _seMap != null) return;

            _bgmMap = new Dictionary<string, AudioClip>(StringComparer.Ordinal);
            _seMap = new Dictionary<string, AudioClip>(StringComparer.Ordinal);

            foreach (var e in bgm)
            {
                if (e == null) continue;
                if (string.IsNullOrEmpty(e.key)) continue;
                if (e.clip == null) continue;
                _bgmMap[e.key] = e.clip;
            }

            foreach (var e in se)
            {
                if (e == null) continue;
                if (string.IsNullOrEmpty(e.key)) continue;
                if (e.clip == null) continue;
                _seMap[e.key] = e.clip;
            }
        }

        public AudioClip GetBGM(string key)
        {
            BuildIfNeeded();
            if (string.IsNullOrEmpty(key)) return null;
            return _bgmMap.TryGetValue(key, out var c) ? c : null;
        }

        public AudioClip GetSE(string key)
        {
            BuildIfNeeded();
            if (string.IsNullOrEmpty(key)) return null;
            return _seMap.TryGetValue(key, out var c) ? c : null;
        }
    }
}