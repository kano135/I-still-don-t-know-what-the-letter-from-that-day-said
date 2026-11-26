using UnityEngine;
using UnityEngine.Events;

// 편지. 줍기 전 대사 → (열어볼까?) → 편지 화면 → 읽은 뒤 대사 → 효과(버프/디버프) → 회상.
public class Letter : MonoBehaviour, IInteractable
{
    public string title = "편지";
    [TextArea(5, 15)] public string body;

    [Tooltip("체크하면 '열어볼까?' 선택이 나온다. 안 열면 효과도 회상도 없다.")]
    public bool askBeforeOpening;
    public LetterEffect effect;
    public string giveItem;                               // 같이 얻는 물건 (예: 팔찌)

    [TextArea(2, 5)] public string[] linesBeforeReading;
    [TextArea(2, 5)] public string[] linesAfterReading;
    public Flashback flashback;                           // 읽은 뒤 회상 (비우면 없음)
    public UnityEvent onRead = new UnityEvent();

    // 이벤트(On Finished 등)에 연결해서 쓰는 용도
    public void Play() => Interact(PlayerController.Instance);

    public void Interact(PlayerController player)
    {
        DialogueManager.Show(linesBeforeReading, () =>
        {
            if (!string.IsNullOrEmpty(giveItem)) GameState.Items.Add(giveItem);
            if (!askBeforeOpening) { Open(player); return; }
            ChoiceUI.Ask(title + "… 열어볼까?", "연다", "열지 않는다", pick =>
            {
                if (pick == 0) { Open(player); return; }
                GameState.Flags.Add("안읽은편지:" + title);
                gameObject.SetActive(false);
            });
        });
    }

    void Open(PlayerController player)
    {
        gameObject.SetActive(false);
        GameState.ReadLetters.Add(title);
        if (askBeforeOpening) GameState.Memory++;
        Sound.Play("편지");
        LetterView.Show(title, body, () => DialogueManager.Show(linesAfterReading, () =>
        {
            ApplyEffect(effect, player);
            if (flashback) flashback.Play();
            onRead.Invoke();
        }));
    }

    public static void ApplyEffect(LetterEffect effect, PlayerController player)
    {
        switch (effect)
        {
            case LetterEffect.HealOne: Health.Instance.Heal(1); break;
            case LetterEffect.SpeedUp: player.AddTimedSpeed(1.3f, 30f); break;
            case LetterEffect.Headache:
                CameraFollow.Shake(3f, 0.08f);
                player.AddTimedSpeed(0.6f, 5f);
                break;
            case LetterEffect.GetFlashlight: GameState.Items.Add("손전등"); break;
            case LetterEffect.HealAll: Health.Instance.Refill(); break;
        }
    }
}
