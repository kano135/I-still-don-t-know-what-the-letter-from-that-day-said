using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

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
