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
        Directory.CreateDirectory("Assets/Resources");

        // 1. Force Unity to include Standard & Diffuse shaders in the Android APK
        string[] shaderNames = { "Standard", "Legacy Shaders/Diffuse", "Mobile/Diffuse", "Unlit/Texture" };
        for (int i = 0; i < shaderNames.Length; i++)
        {
            Shader s = Shader.Find(shaderNames[i]);
            if (s != null)
            {
                Material mat = new Material(s);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/KeepShader_" + i + ".mat");
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 2. Package ID, SDK & 64-bit ARM64 architecture
        PlayerSettings.companyName = "OpenCraft";
        PlayerSettings.productName = "OpenCraft";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.opencraft.game");
        PlayerSettings.bundleVersion = "1.0.1";
        PlayerSettings.Android.bundleVersionCode = 2;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Disabled;

        // 3. Create and save MainScene.unity
        string scenePath = "Assets/MainScene.unity";
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, scenePath);

        string[] scenes = new[] { scenePath };
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

        // 4. Build the Android APK
        var report = BuildPipeline.BuildPlayer(scenes, "build/Android/opencraft.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("BUILD RESULT: " + report.summary.result + " | Errors: " + report.summary.totalErrors);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
