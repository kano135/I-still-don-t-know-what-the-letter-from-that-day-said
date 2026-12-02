using UnityEngine;

// 불을 켜면 근처 귀신이 그 자리로 조사하러 온다. 스위치의 onInteract 에 Lure 를 연결한다.
public class LightLure : MonoBehaviour
{
    public float radius = 14f;

    public void Lure()
    {
        foreach (var g in FindObjectsByType<GuardAI>(FindObjectsSortMode.None))
            if (Vector2.Distance(g.transform.position, transform.position) < radius) g.Alert(transform.position);
    }
}
