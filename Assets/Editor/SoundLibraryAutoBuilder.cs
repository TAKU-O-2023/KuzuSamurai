#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Linq;
using KuzuSamurai.Audio;

public static class SoundLibraryAutoBuilder
{
    [MenuItem("KuzuSamurai/Audio/Build SoundLibrary From Folders")]
    public static void Build()
    {
        var lib = FindOrCreateLibrary();
        if (lib == null) return;

        // ここを好きなパスに
        string bgmFolder = "Assets/Audio/BGM";
        string seFolder = "Assets/Audio/SE";

        lib.bgm.Clear();
        lib.se.Clear();

        var bgmGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { bgmFolder });
        foreach (var g in bgmGuids)
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) continue;

            lib.bgm.Add(new SoundLibrary.Entry
            {
                key = clip.name,
                clip = clip
            });
        }

        var seGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { seFolder });
        foreach (var g in seGuids)
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) continue;

            lib.se.Add(new SoundLibrary.Entry
            {
                key = clip.name,
                clip = clip
            });
        }

        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
        Debug.Log($"SoundLibrary updated  BGM {lib.bgm.Count}  SE {lib.se.Count}");
    }

    static SoundLibrary FindOrCreateLibrary()
    {
        var guid = AssetDatabase.FindAssets("t:SoundLibrary").FirstOrDefault();
        SoundLibrary lib = null;

        if (!string.IsNullOrEmpty(guid))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            lib = AssetDatabase.LoadAssetAtPath<SoundLibrary>(path);
            return lib;
        }

        lib = ScriptableObject.CreateInstance<SoundLibrary>();
        string folder = "Assets/ScriptableObjects/Audio";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Audio");
        }

        string assetPath = $"{folder}/SoundLibrary.asset";
        AssetDatabase.CreateAsset(lib, assetPath);
        AssetDatabase.SaveAssets();
        Selection.activeObject = lib;
        return lib;
    }
}
#endif