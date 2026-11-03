using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 장면이 바뀔 때 검은 화면으로 서서히 어두워졌다 밝아진다.
public class Fader : MonoBehaviour
{
    static Fader inst;
    public static bool IsFading { get; private set; }

    public CanvasGroup black;
    public float seconds = 0.6f;

    void Awake()
    {
        inst = this;
        black.alpha = 1;
        black.blocksRaycasts = false;
        IsFading = false;
    }

    void Start() => StartCoroutine(FadeTo(0));

    public static void LoadScene(string name)
    {
        Time.timeScale = 1;
        if (inst == null) { SceneManager.LoadScene(name); return; }
        inst.StartCoroutine(inst.Out(name));
    }

    IEnumerator Out(string name)
    {
        IsFading = true;
        black.blocksRaycasts = true;
        yield return FadeTo(1);
        SceneManager.LoadScene(name);
    }

    IEnumerator FadeTo(float to)
    {
        float from = black.alpha;
        for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
        {
            black.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        black.alpha = to;
    }
}
