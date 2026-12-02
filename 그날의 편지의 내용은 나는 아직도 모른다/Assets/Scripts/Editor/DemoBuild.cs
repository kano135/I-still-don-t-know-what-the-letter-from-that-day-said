using System.Linq;
using UnityEditor;
using UnityEngine;

// 시연 영상용 윈도우 빌드 (창 모드 1280x720, 뒤에 있어도 계속 돌기). 환경 변수 DEMO_OUT = 출력 exe 경로.
public static class DemoBuild
{
    public static void Build()
    {
        string outPath = System.Environment.GetEnvironmentVariable("DEMO_OUT") ?? "Builds/Demo/Game.exe";
        var oldMode = PlayerSettings.fullScreenMode; var oldBg = PlayerSettings.runInBackground;
        int oldW = PlayerSettings.defaultScreenWidth, oldH = PlayerSettings.defaultScreenHeight;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        try
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var r = BuildPipeline.BuildPlayer(scenes, outPath, BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log("[시연 빌드] " + r.summary.result + " " + outPath);
            if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
        }
        finally
        {
            PlayerSettings.fullScreenMode = oldMode; PlayerSettings.runInBackground = oldBg;
            PlayerSettings.defaultScreenWidth = oldW; PlayerSettings.defaultScreenHeight = oldH;
        }
    }
}
