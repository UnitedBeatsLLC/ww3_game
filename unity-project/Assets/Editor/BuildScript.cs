using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Headless build entry point — run with no editor window:
///   Unity.exe -batchmode -quit -projectPath &lt;project&gt; ^
///            -executeMethod BuildScript.Build -logFile builds/build.log
/// Output: &lt;project&gt;/../builds/WW3_Act1.exe (dev build, Act1_Starter scene).
/// </summary>
public static class BuildScript
{
    public static void Build()
    {
        string[] scenes = { "Assets/Act1_Starter.unity", "Assets/Act2_Protocol.unity" };
        string output = System.IO.Path.GetFullPath(
            System.IO.Path.Combine(Application.dataPath, "..", "..", "builds", "WW3_Act1.exe"));

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[BuildScript] result={report.summary.result} size={report.summary.totalSize} errors={report.summary.totalErrors} -> {output}");

        if (report.summary.result != BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
