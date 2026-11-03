using System.Collections;
using UnityEngine;

// 길 안내하는 남자: 자리(spots)에 서 있다가 주인공이 다가오면 흐려지며 사라져 다음 자리로 옮긴다.
// 마지막 자리에서 사라지면 끝.
public class GuideMan : MonoBehaviour
{
    public Transform[] spots;
    public float vanishDistance = 2.5f;
    public float fadeSeconds = 0.6f;

    SpriteRenderer sr;
    int index;
    bool busy;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (spots.Length > 0) transform.position = spots[0].position;
    }

    void Update()
    {
        var p = PlayerController.Instance;
        if (busy || p == null) return;
        if (Vector2.Distance(p.transform.position, transform.position) < vanishDistance) StartCoroutine(Next());
    }

    IEnumerator Next()
    {
        busy = true;
        yield return Fade(0);
        if (++index >= spots.Length) { gameObject.SetActive(false); yield break; }
        transform.position = spots[index].position;
        yield return Fade(1);
        busy = false;
    }

    IEnumerator Fade(float to)
    {
        Color c = sr.color;
        float from = c.a;
        for (float t = 0; t < fadeSeconds; t += Time.deltaTime)
        {
            c.a = Mathf.Lerp(from, to, t / fadeSeconds);
            sr.color = c;
            yield return null;
        }
        c.a = to;
        sr.color = c;
    }
}
