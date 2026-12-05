using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class LocalChessAndroidBuild
{
    private const string ScenePath = "Assets/Scenes/LocalChess.unity";

    [MenuItem("Build/Local Chess Android APK")]
    public static void BuildFromMenu()
    {
        string path = EditorUtility.SaveFilePanel("Save Local Chess APK", "", "LocalChess.apk", "apk");
        if (string.IsNullOrEmpty(path)) return;

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUtility.DisplayDialog("Android build target",
                "Switch to Android in File > Build Profiles, then run the APK build again.", "OK");
            return;
        }

        Build(path);
    }

    public static void BuildFromCommandLine()
    {
        string[] args = Environment.GetCommandLineArgs();
        int flag = Array.IndexOf(args, "-chessApk");
        if (flag < 0 || flag + 1 >= args.Length)
            throw new BuildFailedException("Pass -chessApk followed by the output path.");
        Build(args[flag + 1]);
    }

    private static void Build(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".apk", StringComparison.OrdinalIgnoreCase))
            throw new BuildFailedException("The output path must end in .apk.");

        bool previousBundle = EditorUserBuildSettings.buildAppBundle;
        bool previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Local Chess APK build ended with {report.summary.result}.");
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = previousBundle;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
        }
    }
}
