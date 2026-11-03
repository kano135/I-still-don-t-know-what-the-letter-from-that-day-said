using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 회상 연출: 화면 흔들림 → 하얗게 번쩍 → 회상 그림 + 대사 → 다시 번쩍 → 원래 화면.
public class FlashbackUI : MonoBehaviour
{
    static FlashbackUI inst;
    public static bool IsPlaying { get; private set; }

    public CanvasGroup whiteFlash;   // 화면 전체를 덮는 흰 이미지
    public Image picture;            // 회상 그림 (화면 가득)

    void Awake()
    {
        inst = this;
        whiteFlash.alpha = 0;
        picture.enabled = false;
    }

    public static void Play(Sprite pic, string[] lines, Action done)
    {
        inst.StartCoroutine(inst.Run(pic, lines, done));
    }

    IEnumerator Run(Sprite pic, string[] lines, Action done)
    {
        IsPlaying = true;
        Sound.Play("회상");
        CameraFollow.Shake(0.6f, 0.15f);
        yield return Fade(1, 0.25f);
        picture.sprite = pic;
        picture.enabled = pic != null;
        yield return Fade(0, 0.5f);

        bool finished = false;
        DialogueManager.Show(lines, () => finished = true);
        yield return new WaitUntil(() => finished);

        yield return Fade(1, 0.2f);
        picture.enabled = false;
        yield return Fade(0, 0.4f);
        IsPlaying = false;
        done?.Invoke();
    }

    IEnumerator Fade(float to, float seconds)
    {
        float from = whiteFlash.alpha;
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            whiteFlash.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        whiteFlash.alpha = to;
    }
}
