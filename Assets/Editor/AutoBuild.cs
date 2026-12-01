using UnityEditor;
using System.IO;

public class AutoBuild
{
    public static void BuildAndroid()
    {
        Directory.CreateDirectory("build/Android");
        string[] scenes = new string[EditorBuildSettings.scenes.Length];
        for (int i = 0; i < scenes.Length; i++)
            scenes[i] = EditorBuildSettings.scenes[i].path;
        if (scenes.Length == 0 && File.Exists("Assets/MainScene.unity"))
            scenes = new[] { "Assets/MainScene.unity" };

        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        EditorUserBuildSettings.buildAppBundle = false;
        BuildPipeline.BuildPlayer(scenes, "build/Android/opencraft.apk", BuildTarget.Android, BuildOptions.None);
    }
}
