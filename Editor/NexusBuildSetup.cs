#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Automatically registers the prototype scene in the Android/player build list.
/// </summary>
[InitializeOnLoad]
public static class NexusBuildSetup
{
    private const string ScenePath = "Assets/Scenes/PrototypeArena.unity";

    static NexusBuildSetup()
    {
        EditorApplication.delayCall += EnsureSceneInBuildSettings;
    }

    private static void EnsureSceneInBuildSettings()
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == ScenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("NEXUS: PrototypeArena added to Build Settings.");
        }
    }
}
#endif
