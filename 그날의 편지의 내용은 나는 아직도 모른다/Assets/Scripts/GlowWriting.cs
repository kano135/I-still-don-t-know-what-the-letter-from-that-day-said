using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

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
