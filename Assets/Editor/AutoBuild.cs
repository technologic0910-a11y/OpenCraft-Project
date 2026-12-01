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

        // 1. Set required Android Package Name & SDK settings
        PlayerSettings.companyName = "OpenCraft";
        PlayerSettings.productName = "OpenCraft";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.opencraft.game");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        EditorUserBuildSettings.buildAppBundle = false;

        // 2. Create and save a real MainScene.unity file so BuildPlayer has a scene to compile
        string scenePath = "Assets/MainScene.unity";
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, scenePath);

        string[] scenes = new[] { scenePath };
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

        // 3. Build the APK and report any Gradle/SDK errors clearly
        var report = BuildPipeline.BuildPlayer(scenes, "build/Android/opencraft.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("BUILD RESULT: " + report.summary.result + " | Errors: " + report.summary.totalErrors);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
