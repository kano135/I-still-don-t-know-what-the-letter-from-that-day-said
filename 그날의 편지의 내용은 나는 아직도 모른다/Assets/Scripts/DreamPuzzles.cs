using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 꿈속 폐병원 장치들. 빌더(StageBuilder)가 지도 글자로 배치한다.

// 금고 속 물건 등: Give() 하면 대사 → 아이템 · 플래그
public class Reward : MonoBehaviour
{
    public string item, flag;
    [TextArea(2, 5)] public string[] lines;
    public UnityEvent onGiven = new UnityEvent();

    public void Give() => DialogueManager.Show(lines, () =>
    {
        if (!string.IsNullOrEmpty(item)) GameState.Items.Add(item);
        if (!string.IsNullOrEmpty(flag)) GameState.Flags.Add(flag);
        Sound.Play("아이템");
        onGiven.Invoke();
    });
}

// 어두울 때만 보이는 글씨 (전체 조명이 밝아지면 사라진다)
public class GlowWriting : MonoBehaviour
{
    public Light2D globalLight;
    public float visibleBelow = 0.25f;
    SpriteRenderer sr;
    TMP_Text text;

    void Awake() { sr = GetComponent<SpriteRenderer>(); text = GetComponent<TMP_Text>(); }

    void Update()
    {
        if (!globalLight) return;
        float a = Mathf.Clamp01((visibleBelow - globalLight.intensity) / visibleBelow) * (0.75f + 0.25f * Mathf.Sin(Time.time * 1.7f));
        if (sr) { var c = sr.color; c.a = a; sr.color = c; }
        if (text) { var c = text.color; c.a = a; text.color = c; }
    }
}

// 정해진 순서로 켜야 하는 것들 (TV 3대 등). 틀리면 처음부터.
public class SequencePuzzle : MonoBehaviour
{
    public int count = 3;
    [TextArea(2, 5)] public string[] linesWrong = { "(치직— 전부 꺼져 버렸다.)" };
    public UnityEvent onSolved = new UnityEvent();
    public UnityEvent onReset = new UnityEvent();
    int next;
    bool solved;

    public bool Press(int index)
    {
        if (solved) return true;
        if (index != next)
        {
            next = 0;
            DialogueManager.Show(linesWrong);
            onReset.Invoke();
            return false;
        }
        next++;
        if (next >= count) { solved = true; onSolved.Invoke(); }
        return true;
    }
}

public class SequenceStep : MonoBehaviour, IInteractable
{
    public SequencePuzzle puzzle;
    public int index;
    [TextArea(2, 5)] public string[] linesOn = { "(찰칵. 화면에 지직거리는 빛이 들어온다.)" };
    public Sprite onSprite;
    Sprite offSprite;
    SpriteRenderer sr;
    bool on;

    void Start() { sr = GetComponent<SpriteRenderer>(); offSprite = sr ? sr.sprite : null; puzzle.onReset.AddListener(TurnOff); }

    public void Interact(PlayerController player)
    {
        if (on) { DialogueManager.Show(new[] { "(켜져 있다.)" }); return; }
        if (!puzzle.Press(index)) return;
        on = true;
        if (sr) sr.color = new Color(0.8f, 1f, 0.9f);
        DialogueManager.Show(linesOn);
    }

    void TurnOff() { on = false; if (sr) sr.color = Color.white; }
}

// 무너진 바닥 구멍: 밟으면 떨어져 마지막 체크포인트로 (하트는 안 깎는다)
public class Hole : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponentInParent<PlayerController>();
        if (!p || p.IsHidden) return;
        Sound.Play("피격");
        CameraFollow.Shake(0.25f, 0.2f);
        DialogueManager.Show(new[] { "(발밑이 꺼졌다—)", "……", "(다시 정신을 차려 보니, 아까 그 자리다.)" });
        p.TeleportTo(Checkpoint.Last ?? p.StartPosition);
    }
}

// 다가가면 사라지는 그림자 (복도 끝의 아이, 의자 위 얼룩 등)
public class Apparition : MonoBehaviour
{
    public float vanishDistance = 3f;
    public float alpha = 0.55f;
    SpriteRenderer sr;
    float fade = -1;

    void Start() { sr = GetComponent<SpriteRenderer>(); if (sr) sr.color = new Color(0.05f, 0.05f, 0.1f, alpha); }

    void Update()
    {
        var p = PlayerController.Instance;
        if (!sr || !p) return;
        if (fade < 0)
        {
            if (Vector2.Distance(p.transform.position, transform.position) < vanishDistance) { fade = 1; Sound.Play("숨기"); }
            return;
        }
        fade -= Time.deltaTime * 1.5f;
        sr.color = new Color(0.05f, 0.05f, 0.1f, alpha * Mathf.Max(0, fade));
        if (fade <= 0) gameObject.SetActive(false);
    }
}

// 꿈 연출: 형광등 깜빡임 + 화면 가장자리 안개
public class DreamFX : MonoBehaviour
{
    public Light2D globalLight;
    public string fogSprite = "UI_회상전환";
    public Color fogColor = new Color(0.55f, 0.6f, 0.78f, 0.35f);
    float nextFlicker, flickerEnd, baseIntensity = -1;
    Image fog;

    void Start()
    {
        var canvasGo = new GameObject("안개", typeof(Canvas), typeof(CanvasScaler));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -10;   // 대화창 등 게임 UI 아래
        fog = new GameObject("안개 그림", typeof(Image)).GetComponent<Image>();
        fog.transform.SetParent(canvasGo.transform, false);
        var rt = fog.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        fog.raycastTarget = false;
        var s = GameArt.Current ? GameArt.Current.FindSprite(fogSprite) : null;
        if (s) fog.sprite = s; else fog.enabled = false;
        fog.color = fogColor;
        nextFlicker = Time.time + Random.Range(3f, 8f);
    }

    void Update()
    {
        if (fog) { var c = fogColor; c.a *= 0.75f + 0.25f * Mathf.Sin(Time.time * 0.6f); fog.color = c; }
        if (!globalLight) return;
        if (Time.time >= nextFlicker && flickerEnd < Time.time)
        {
            baseIntensity = globalLight.intensity;
            globalLight.intensity *= 0.35f;
            flickerEnd = Time.time + Random.Range(0.06f, 0.22f);
            nextFlicker = Time.time + Random.Range(3f, 9f);
        }
        else if (baseIntensity >= 0 && Time.time >= flickerEnd)
        {
            // 깜빡이는 동안 스위치·퓨즈로 불이 바뀌었으면 그 값을 존중
            if (globalLight.intensity < baseIntensity) globalLight.intensity = baseIntensity;
            baseIntensity = -1;
        }
    }
}
