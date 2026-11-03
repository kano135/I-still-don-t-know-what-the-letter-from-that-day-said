using UnityEngine;

// 두통 (스테이지4): 가끔 화면이 흔들리고 잠깐 느려진다. 쓰러지지는 않는다.
public class Headache : MonoBehaviour
{
    public float minInterval = 8f, maxInterval = 15f;
    public float shakeSeconds = 1.2f, shakePower = 0.1f;

    float next;

    void Start() => next = Time.time + Random.Range(minInterval, maxInterval);

    void Update()
    {
        if (Time.time < next) return;
        float k = GameState.Flags.Contains("두통약") ? 2f : GameState.Flags.Contains("두통약안먹음") ? 0.6f : 1f;
        next = Time.time + Random.Range(minInterval, maxInterval) * k;
        CameraFollow.Shake(shakeSeconds, shakePower);
        Sound.Play("두통");
        if (PlayerController.Instance) PlayerController.Instance.AddTimedSpeed(0.5f, shakeSeconds);
    }
}
