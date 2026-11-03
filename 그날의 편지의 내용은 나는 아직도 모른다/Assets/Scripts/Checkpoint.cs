using UnityEngine;

// 지나가면 저장되는 지점. 하트가 0이 되면 여기서 다시 시작한다.
public class Checkpoint : MonoBehaviour
{
    public static Vector3? Last;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponentInParent<PlayerController>() || Last == transform.position) return;
        Last = transform.position;
        SaveSystem.Save();
    }

    // 이벤트(On Interact 등)에 연결해서 쓰는 용도
    public void RespawnPlayer() => Respawn();

    public static void Respawn()
    {
        var p = PlayerController.Instance;
        p.SetHidden(null);
        p.TeleportTo(Last ?? p.StartPosition);
        Health.Instance.Refill();
        foreach (var g in FindObjectsByType<GuardAI>(FindObjectsSortMode.None)) g.ResetToStart();
        if (GameTimer.Instance) GameTimer.Instance.RestartIfStarted();

        if (GameState.Flags.Add("첫실패"))
            ChoiceUI.Ask("(다시 눈을 떴다.)", new[] { "\"…괜찮아. 다시 하면 돼.\"", "\"…또 망쳤어.\"" }, i =>
            {
                if (i == 0) GameState.Heart++;
                else GameState.Guilt++;
            });
    }
}
