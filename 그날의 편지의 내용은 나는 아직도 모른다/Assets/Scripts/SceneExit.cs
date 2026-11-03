using UnityEngine;

// 밟으면 다음 스테이지로. 그 스테이지가 아직 없으면 안내 대사만 나온다.
public class SceneExit : MonoBehaviour
{
    public string sceneName;
    [TextArea(2, 5)] public string[] linesIfMissing = { "(다음 스테이지는 아직 만들지 않았어요.)" };

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>()) Go();
    }

    public void Go()
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName)) Fader.LoadScene(sceneName);
        else DialogueManager.Show(linesIfMissing);
    }
}
