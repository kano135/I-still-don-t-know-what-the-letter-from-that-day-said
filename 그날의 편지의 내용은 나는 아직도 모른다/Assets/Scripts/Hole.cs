using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 무너진 바닥 구멍: 밟으면 떨어져 마지막 체크포인트로 (하트는 안 깎는다)
public class Hole : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponentInParent<PlayerController>();
        if (!p || p.IsHidden) return;
        Sound.Play("피격");
        CameraFollow.Shake(0.25f, 0.2f);
        DialogueManager.Show(new[] { "(발밑이 꺼졌다—)", "……", "(다시 정신을 차려 보니, 아까 그 자리다.)" });
        p.TeleportTo(Checkpoint.Last ?? p.StartPosition);
    }
}
