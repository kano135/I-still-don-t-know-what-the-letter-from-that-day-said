using UnityEngine;
using UnityEngine.Events;

// 자동으로 나오는 대사. 장면 시작 때(playOnStart), 주인공이 밟았을 때, 또는 이벤트로 Play().
public class StoryTrigger : MonoBehaviour
{
    public bool playOnStart;
    public bool onlyOnce = true;
    [TextArea(2, 5)] public string[] lines;
    public UnityEvent onFinished = new UnityEvent();

    bool played;

    void Start()
    {
        if (playOnStart) Play();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!playOnStart && other.GetComponentInParent<PlayerController>()) Play();
    }

    public void Play()
    {
        if (onlyOnce && played) return;
        played = true;
        DialogueManager.Show(lines, onFinished.Invoke);
    }
}
