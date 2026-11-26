using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 명령줄 확인용: 장면을 열고 그림을 끼운 상태로 주인공 주변을 찍어 Temp/snap_<장면>.png 로 저장한다.
public static class ArtSnapshot
{
    public static void Run()
    {
        foreach (var scene in new[] { "01_Stage1_Hospital", "01b_Hospital_2F", "01c_Hospital_1F" })
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + scene + ".unity");
            var awake = typeof(ArtSlot).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var s in Object.FindObjectsByType<ArtSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None)) awake.Invoke(s, null);
            var tileAwake = typeof(TileArt).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var t in Object.FindObjectsByType<TileArt>(FindObjectsSortMode.None)) tileAwake.Invoke(t, null);

            var player = GameObject.Find("주인공");
            var cam = new GameObject("snapcam").AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 6;
            cam.backgroundColor = Color.black; cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = (player ? (Vector3)player.transform.position : Vector3.zero) + new Vector3(0, 0, -10);
            var rt = new RenderTexture(960, 540, 24);
            cam.targetTexture = rt; cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(960, 540, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); tex.Apply();
            var dir = System.Environment.GetEnvironmentVariable("SNAP_DIR") ?? "Logs";
            File.WriteAllBytes(Path.Combine(dir, "snap_" + scene + ".png"), tex.EncodeToPNG());
        }
    }
}
