using UnityEngine;

// 주인공을 따라다니는 캐릭터 (스테이지4 동생).
// shortcut: 길찾기 없이 직선으로 따라온다 — 벽이 많은 맵이면 길찾기 필요.
[RequireComponent(typeof(Rigidbody2D))]
public class FollowTarget : MonoBehaviour
{
    public Transform target;
    public float keepDistance = 1.2f;
    public float speed = 3f;

    Rigidbody2D rb;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void FixedUpdate()
    {
        if (target == null) { rb.linearVelocity = Vector2.zero; return; }
        Vector2 to = (Vector2)target.position - rb.position;
        rb.linearVelocity = to.magnitude > keepDistance ? to.normalized * speed : Vector2.zero;
    }
}
