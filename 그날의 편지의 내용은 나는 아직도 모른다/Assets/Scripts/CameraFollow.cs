using UnityEngine;

// 카메라가 주인공을 부드럽게 따라가고, 필요하면 흔들린다(두통, 피격, 회상).
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 8f;

    static CameraFollow inst;
    Vector3 followPos;
    float shakeUntil, shakePower;

    void Awake()
    {
        inst = this;
        followPos = transform.position;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = new Vector3(target.position.x, target.position.y, transform.position.z);
        followPos = Vector3.Lerp(followPos, goal, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        Vector3 shake = Time.time < shakeUntil ? (Vector3)(Random.insideUnitCircle * shakePower) : Vector3.zero;
        transform.position = followPos + shake;
    }

    public static void Shake(float seconds, float power)
    {
        if (inst == null) return;
        inst.shakeUntil = Time.time + seconds;
        inst.shakePower = power;
    }
}
