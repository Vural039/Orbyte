using System.IO;
using Orbyte;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class OrbyteBuild
{
    const string ScenePath = "Assets/Orbyte/Scenes/Oyun.unity";

    /// Oyun sahnesi derleme listesinde yoksa bir kez ekler ve ekranı dikeye kilitler.
    [InitializeOnLoadMethod]
    static void FirstSetup() => EditorApplication.delayCall += () =>
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        foreach (var s in EditorBuildSettings.scenes) if (s.path == ScenePath) return;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        AssetDatabase.SaveAssets();
        Debug.Log("Orbyte: oyun sahnesi derleme listesine eklendi, ekran dikeye ayarlandı.");
    };

    [MenuItem("Orbyte/Android APK Al")]
    public static void Android()
    {
        if (!VerifyLevels()) throw new BuildFailedException("Çözülemeyen bölüm var, Console'a bak.");

        PlayerSettings.companyName = "Vural Parlak";
        PlayerSettings.productName = "Orbyte";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.vuralparlak.orbyte");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Orbyte/ikon.png") }, IconKind.Any);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorUserBuildSettings.buildAppBundle = false;

        Directory.CreateDirectory("Builds");
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Builds/Orbyte.apk",
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException("APK alınamadı: " + report.summary.result);
        Debug.Log("APK hazır: " + Path.GetFullPath("Builds/Orbyte.apk"));
        if (!Application.isBatchMode) EditorUtility.RevealInFinder("Builds/Orbyte.apk");
    }

    [MenuItem("Orbyte/Bölümleri Doğrula")]
    static void VerifyMenu() => VerifyLevels();

    static bool VerifyLevels()
    {
        bool ok = true;
        for (int i = 1; i <= Orbyte.Progress.LevelCount; i++)
        {
            var level = AssetDatabase.LoadAssetAtPath<LevelData>($"Assets/Orbyte/Resources/Levels/Level{i:00}.asset");
            Sim sim = level == null ? null : level.CreateSim(level.SolutionBodies());
            while (sim != null && sim.Step() == SimResult.Flying) { }
            if (sim != null && sim.result == SimResult.Goal && sim.crystalTaken) continue;
            Debug.LogError($"Bölüm {i} çözülemiyor: {(sim == null ? "dosya yok" : sim.result.ToString())}");
            ok = false;
        }
        if (ok) Debug.Log("30 bölümün hepsi üç yıldızla çözülebiliyor.");
        return ok;
    }
}
