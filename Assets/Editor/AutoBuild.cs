using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class AutoBuild
{
    public static void BuildAndroid()
    {
        Directory.CreateDirectory("build/Android");

        // 1. Package ID, SDK & 64-bit ARM64 architecture (required by modern Android tablets!)
        PlayerSettings.companyName = "OpenCraft";
        PlayerSettings.productName = "OpenCraft";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.opencraft.game");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Disabled;

        // 2. Create and save MainScene.unity
        string scenePath = "Assets/MainScene.unity";
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, scenePath);

        string[] scenes = new[] { scenePath };
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

        // 3. Build signed Development/Debug-key APK
        var report = BuildPipeline.BuildPlayer(scenes, "build/Android/opencraft.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("BUILD RESULT: " + report.summary.result + " | Errors: " + report.summary.totalErrors);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
