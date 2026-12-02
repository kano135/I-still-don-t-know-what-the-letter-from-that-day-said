using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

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
