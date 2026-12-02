using UnityEngine;
using UnityEngine.UI;

// 하트 3칸. 0이 되면 마지막 체크포인트로 돌아간다.
public class Health : MonoBehaviour
{
    public static Health Instance { get; private set; }

    public int max = 3;
    public float invincibleTime = 1.5f;   // 맞은 뒤 무적 시간
    public Image[] hearts;

    public int Current { get; private set; }
    float safeUntil;

    void Awake()
    {
        Instance = this;
        Current = max;
    }

    void Start() => Refresh();

    public void Damage()
    {
        if (Autopilot.Active) return;   // 시연 영상: 잡혀도 하트가 안 줄어 순서가 끊기지 않게
        if (Time.time < safeUntil) return;
        safeUntil = Time.time + invincibleTime;
        Current--;
        CameraFollow.Shake(0.3f, 0.15f);
        Sound.Play("피격");
        Refresh();
        if (Current <= 0) { Checkpoint.Respawn(); return; }
        if (Current == 1 && GameState.HasItem("남은 붕대") && !ChoiceUI.IsOpen && !DialogueManager.IsOpen)
            ChoiceUI.Ask("남은 붕대가 있다.", new[] { "감는다", "아낀다" }, i =>
            {
                if (i != 0) return;
                GameState.Items.Remove("남은 붕대");
                Heal(1);
            });
    }

    public void Heal(int amount)
    {
        Current = Mathf.Min(max, Current + amount);
        Refresh();
    }

    public void Refill()
    {
        Current = max;
        Refresh();
    }

    void Refresh()
    {
        var art = GameArt.Current;
        Sprite full = art ? art.FindSprite("하트") : null;
        Sprite empty = art ? art.FindSprite("빈 하트") : null;
        for (int i = 0; i < hearts.Length; i++)
        {
            bool on = i < Current;
            Sprite s = on ? full : (empty ? empty : full);
            if (s) hearts[i].sprite = s;
            if (on) hearts[i].color = full ? Color.white : new Color(0.9f, 0.2f, 0.25f);
            else hearts[i].color = empty ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.6f);
        }
    }
}
