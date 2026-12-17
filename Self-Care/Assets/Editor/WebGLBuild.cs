using UnityEditor;
using UnityEngine;

// Batchmode entry point:
//   Unity.exe -batchmode -quit -projectPath Self-Care -executeMethod WebGLBuild.Build -logFile -
// Writes a compressed WebGL build to ../deploy/webgl (repo root).
public static class WebGLBuild
{
    public static void Build()
    {
        // Gzip + decompression fallback: the build runs from any static server, no Content-Encoding headers needed.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/main.unity" },
            locationPathName = "../deploy/webgl",
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });
        Debug.Log("WebGL build: " + report.summary.result + ", " + report.summary.totalSize + " bytes");
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
