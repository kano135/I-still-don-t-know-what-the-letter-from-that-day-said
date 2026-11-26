using UnityEngine;
using UnityEngine.Events;

// 회상 장면 하나. 그림은 GameArt 의 pictureName 칸에서 가져온다.
public class Flashback : MonoBehaviour
{
    public string pictureName = "회상1";
    [TextArea(2, 5)] public string[] lines;
    public bool onlyOnce = true;
    public UnityEvent onFinished = new UnityEvent();

    bool played;

    public void Play()
    {
        if (onlyOnce && played) return;
        played = true;
        var pic = GameArt.Current ? GameArt.Current.FindSprite(pictureName) : null;
        FlashbackUI.Play(pic, lines, onFinished.Invoke);
    }
}
