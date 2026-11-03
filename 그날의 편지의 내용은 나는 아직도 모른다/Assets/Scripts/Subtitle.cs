using TMPro;
using UnityEngine;

// 화면 위쪽에 잠깐 떴다 사라지는 글. 게임을 멈추지 않는다 (괴물 목소리, 혼잣말).
public class Subtitle : MonoBehaviour
{
    static Subtitle inst;

    public TMP_Text text;
    float hideAt;

    void Awake()
    {
        inst = this;
        text.gameObject.SetActive(false);
    }

    public static void Show(string s, float seconds = 3f)
    {
        if (!inst) return;
        inst.text.text = GameState.Fill(s);
        inst.text.gameObject.SetActive(true);
        inst.hideAt = Time.unscaledTime + seconds;
    }

    void Update()
    {
        if (text.gameObject.activeSelf && Time.unscaledTime > hideAt) text.gameObject.SetActive(false);
    }
}
