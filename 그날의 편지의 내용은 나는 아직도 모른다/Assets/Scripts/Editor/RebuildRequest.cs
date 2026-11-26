using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

// 에디터가 열려 있을 때 바깥(클로드)에서 다시 만들기를 부탁하는 통로.
// Library/rebuild_request.txt 가 있으면 코드 다시 불러온 직후 한 번: 그림 연결 → 장면 전부 다시 만들기 → 캡처.
// 파일 내용 = 캡처를 저장할 폴더 (비우면 Logs).
[InitializeOnLoad]
static class RebuildRequest
{
    const string Flag = "Library/rebuild_request.txt";

    static RebuildRequest()
    {
        if (!File.Exists(Flag)) return;
        var snapDir = File.ReadAllText(Flag).Trim();
        File.Delete(Flag);
        EditorApplication.delayCall += () =>
        {
            ArtLinker.Link();
            StageBuilder.BuildAllForTest();
            System.Environment.SetEnvironmentVariable("SNAP_DIR", snapDir.Length > 0 ? snapDir : "Logs");
            ArtSnapshot.Run();
            EditorSceneManager.OpenScene("Assets/Scenes/01_Stage1_Hospital.unity");
            File.WriteAllText("Library/rebuild_done.txt", System.DateTime.Now.ToString("s"));
            UnityEngine.Debug.Log("[남겨진편지] 바깥 부탁으로 다시 만들기 완료");
        };
    }
}
