using UnityEngine;

// 장면이 시작되면 배경음악을 튼다 (GameSound 의 이름).
public class SceneMusic : MonoBehaviour
{
    public string music;

    void Start() => Sound.PlayMusic(music);
}
