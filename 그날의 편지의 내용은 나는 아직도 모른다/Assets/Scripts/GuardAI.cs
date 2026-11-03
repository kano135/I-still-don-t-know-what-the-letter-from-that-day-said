using UnityEngine;

// 경비원: 순찰 → 주인공을 보면 추격 → 놓치면 순찰로 복귀.
// 뛰는 소리, 핏자국에도 반응한다. 닿으면 하트 1칸.
[RequireComponent(typeof(Rigidbody2D))]
public class GuardAI : MonoBehaviour
{
    public Transform[] waypoints;
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3f;
    public float waitAtPoint = 1f;
    public float viewDistance = 4f;
    public float viewAngle = 70f;
    public float hearRunDistance = 3f;
    public float giveUpTime = 3f;
    public float catchDistance = 0.8f;
    public LayerMask wallMask;           // 시야를 가리는 벽
    public GameObject alertIcon;         // 머리 위 "!"
    public MeshFilter visionCone;        // 시야 부채꼴 (비우면 안 그림)
    public Color coneColor = new Color(1f, 0.9f, 0.3f, 0.25f);
    public string alertSound = "발각";

    enum State { Patrol, Investigate, Chase, Return }
    State state;
    Rigidbody2D rb;
    Vector3 startPos;
    Vector2 facing = Vector2.down, target, moveDir;
    float moveSpeed, waitUntil, lastSeenTime;
    int wp;
    BloodDrop investigatingDrop;
    Mesh mesh;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
        if (visionCone)
        {
            mesh = new Mesh();
            visionCone.mesh = mesh;
            var mr = visionCone.GetComponent<MeshRenderer>();
            var sr = GetComponent<SpriteRenderer>();
            if (mr && sr) { mr.sortingLayerID = sr.sortingLayerID; mr.sortingOrder = sr.sortingOrder - 1; }
        }
        ResetToStart();
    }

    public void ResetToStart()
    {
        transform.position = startPos;
        rb.position = startPos;
        rb.linearVelocity = Vector2.zero;
        state = State.Patrol;
        wp = 0;
        waitUntil = 0;
        investigatingDrop = null;
    }

    void Update()
    {
        var p = PlayerController.Instance;
        if (p == null) return;
        Vector2 pos = transform.position, pp = p.transform.position;

        if (!p.IsHidden && CanSee(pp))
        {
            if (state != State.Chase) Sound.Play(alertSound);
            state = State.Chase;
            target = pp;
            lastSeenTime = Time.time;
            waitUntil = 0;
        }
        else if (state != State.Chase && !p.IsHidden && p.IsRunning && Vector2.Distance(pos, pp) < hearRunDistance)
        {
            Investigate(pp, null);
        }
        else if (state != State.Chase && investigatingDrop == null)
        {
            foreach (var d in BloodDrop.All)
                if (CanSee(d.transform.position)) { Investigate(d.transform.position, d); break; }
        }

        Vector2 dest = pos;
        float speed = patrolSpeed;
        switch (state)
        {
            case State.Patrol:
                if (waypoints.Length == 0) break;
                dest = waypoints[wp].position;
                if (Arrived(dest) && Wait()) wp = (wp + 1) % waypoints.Length;
                break;
            case State.Investigate:
                dest = target;
                if (Arrived(dest))
                {
                    if (investigatingDrop) { Destroy(investigatingDrop.gameObject); investigatingDrop = null; }
                    if (Wait()) state = State.Return;
                }
                break;
            case State.Chase:
                dest = target;
                speed = chaseSpeed;
                if (!p.IsHidden && Vector2.Distance(pos, pp) < catchDistance)
                {
                    Health.Instance.Damage();
                    state = State.Return;
                }
                else if (Time.time - lastSeenTime > giveUpTime) state = State.Return;
                break;
            case State.Return:
                dest = waypoints.Length > 0 ? (Vector2)waypoints[wp].position : (Vector2)startPos;
                if (Arrived(dest)) state = State.Patrol;
                break;
        }

        moveDir = Arrived(dest) ? Vector2.zero : (dest - pos).normalized;
        moveSpeed = speed;
        if (moveDir != Vector2.zero) facing = moveDir;
        if (alertIcon) alertIcon.SetActive(state == State.Chase);
        if (mesh) DrawCone();
    }

    // shortcut: 길찾기 없이 목표로 직진한다. 벽 모서리에 걸릴 수 있음 — 맵이 복잡해지면 A* 길찾기로 바꾸기.
    void FixedUpdate() => rb.linearVelocity = moveDir * moveSpeed;

    void Investigate(Vector2 at, BloodDrop drop)
    {
        state = State.Investigate;
        target = at;
        investigatingDrop = drop;
        waitUntil = 0;
    }

    bool Arrived(Vector2 dest) => Vector2.Distance(transform.position, dest) < 0.15f;

    // 도착한 뒤 잠깐 서 있기. 다 기다렸으면 true.
    bool Wait()
    {
        if (waitUntil == 0) waitUntil = Time.time + waitAtPoint;
        if (Time.time < waitUntil) return false;
        waitUntil = 0;
        return true;
    }

    bool CanSee(Vector2 point)
    {
        Vector2 from = transform.position, to = point - from;
        if (to.magnitude > viewDistance) return false;
        if (Vector2.Angle(facing, to) > viewAngle / 2) return false;
        return !Physics2D.Linecast(from, point, wallMask);
    }

    void DrawCone()
    {
        const int rays = 20;
        var verts = new Vector3[rays + 2];
        var colors = new Color[rays + 2];
        var tris = new int[rays * 3];
        Vector2 origin = transform.position;
        verts[0] = visionCone.transform.InverseTransformPoint(origin);
        float start = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg - viewAngle / 2;
        for (int i = 0; i <= rays; i++)
        {
            float a = (start + viewAngle * i / rays) * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var hit = Physics2D.Raycast(origin, dir, viewDistance, wallMask);
            verts[i + 1] = visionCone.transform.InverseTransformPoint(origin + dir * (hit ? hit.distance : viewDistance));
            if (i < rays) { tris[i * 3] = 0; tris[i * 3 + 1] = i + 2; tris[i * 3 + 2] = i + 1; }
        }
        for (int i = 0; i < colors.Length; i++) colors[i] = state == State.Chase ? new Color(1f, 0.2f, 0.2f, coneColor.a) : coneColor;
        mesh.Clear();
        mesh.vertices = verts;
        mesh.colors = colors;
        mesh.triangles = tris;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}
