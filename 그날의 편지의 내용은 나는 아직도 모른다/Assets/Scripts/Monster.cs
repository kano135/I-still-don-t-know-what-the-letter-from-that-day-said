using System.Collections.Generic;
using UnityEngine;

// 괴물: 움직임은 GuardAI 그대로(순찰, 시야, 추격). 손전등 빛을 맞으면 멈칫하고, 오래 맞으면 사라진다.
[RequireComponent(typeof(GuardAI))]
public class Monster : MonoBehaviour
{
    public static readonly List<Monster> All = new List<Monster>();

    public float lightToDie = 1.5f;   // 몇 초 비추면 사라지는지
    public float stunTime = 0.4f;     // 빛이 끊긴 뒤 멈춰 있는 시간

    // 사라질 때 들리는 목소리 (괴물 = 주인공의 죄책감). 차례대로 돌아가며.
    public static string[] voices = { "…늦었어.", "…네 탓이야.", "…왜 앉아 있었어.", "…놓쳤어." };
    static int killed;

    GuardAI ai;
    Rigidbody2D rb;
    SpriteRenderer sr;
    float hp, stunUntil;

    void Awake()
    {
        ai = GetComponent<GuardAI>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        hp = lightToDie;
    }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    public void HitByLight(float dt)
    {
        hp -= dt;
        stunUntil = Time.time + stunTime;
        ai.enabled = false;
        rb.linearVelocity = Vector2.zero;
        if (hp > 0) return;
        Sound.Play("괴물");
        GameState.Guilt++;
        string voice = voices[killed % voices.Length];
        Subtitle.Show(killed == 0 ? voice + "\n\n(…지금… 뭐라고…)" : voice);
        killed++;
        gameObject.SetActive(false);
    }

    void Update()
    {
        bool stunned = Time.time < stunUntil;
        if (sr) sr.enabled = !stunned || (int)(Time.time * 20) % 2 == 0;   // 깜빡임
        if (!stunned && !ai.enabled) ai.enabled = true;
    }
}
