using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 주인공: 이동(방향키/WASD), 뛰기(Shift), 조사(E/Space), 숨기.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    // 창이 닫힌 프레임. 같은 E 입력으로 바로 다시 조사하지 않게 막는다.
    public static int InputBlockedFrame = -1;

    public float walkSpeed = 2.5f;
    public float runSpeed = 4.5f;
    [HideInInspector] public float speedMultiplier = 1f;   // 출혈이 바꾼다

    public bool IsMoving { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsHidden { get; private set; }
    public Vector2 Facing { get; private set; } = Vector2.down;
    public static Vector2 AutoMove;   // 시연 자동 플레이가 정하는 이동 방향 (평소엔 0)
    public Vector3 StartPosition { get; private set; }

    Rigidbody2D rb;
    SpriteRenderer sr;
    HideSpot currentHide;
    Vector2 move;
    float timedMultiplier = 1f, timedUntil;
    readonly List<IInteractable> nearby = new List<IInteractable>();

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        StartPosition = transform.position;
        Checkpoint.Last = null;   // 새 스테이지 시작
        if (SaveSystem.PendingPosition.HasValue)   // 이어하기
        {
            TeleportTo(SaveSystem.PendingPosition.Value);
            Checkpoint.Last = SaveSystem.PendingPosition;
            SaveSystem.PendingPosition = null;
        }
    }

    void Start() => SaveSystem.Save();

    static bool UIOpen =>
        DialogueManager.IsOpen || ChoiceUI.IsOpen || PasswordUI.IsOpen || LetterView.IsOpen || FlashbackUI.IsPlaying ||
        PauseMenu.IsOpen || Fader.IsFading || Time.frameCount <= InputBlockedFrame;

    void Update()
    {
        move = Vector2.zero;
        IsMoving = IsRunning = false;
        var kb = Keyboard.current;
        if (kb == null || UIOpen) return;

        bool interact = kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
        if (IsHidden)
        {
            if (interact) currentHide.Interact(this);
            return;
        }

        float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1 : 0) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1 : 0);
        float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1 : 0) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1 : 0);
        if (AutoMove != Vector2.zero) { x = AutoMove.x; y = AutoMove.y; }   // 시연 자동 플레이
        move = new Vector2(x, y).normalized;
        IsMoving = move != Vector2.zero;
        IsRunning = IsMoving && kb.leftShiftKey.isPressed;
        if (IsMoving) Facing = move;

        if (interact) Nearest()?.Interact(this);
    }

    void FixedUpdate()
    {
        if (!rb.simulated) return;
        float mult = speedMultiplier * (Time.time < timedUntil ? timedMultiplier : 1f);
        rb.linearVelocity = move * (IsRunning ? runSpeed : walkSpeed) * mult;
    }

    // E 와 같음 (시연 자동 플레이용)
    public void InteractNow()
    {
        if (UIOpen) return;
        if (IsHidden) { currentHide.Interact(this); return; }
        Nearest()?.Interact(this);
    }

    IInteractable Nearest()
    {
        nearby.RemoveAll(i => (UnityEngine.Object)i == null || !((Component)i).gameObject.activeInHierarchy);
        IInteractable best = null;
        float bestDist = float.MaxValue;
        foreach (var i in nearby)
        {
            float d = Vector2.Distance(transform.position, ((Component)i).transform.position);
            if (d < bestDist) { best = i; bestDist = d; }
        }
        return best;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var i = other.GetComponent<IInteractable>();
        if (i != null && !nearby.Contains(i)) nearby.Add(i);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var i = other.GetComponent<IInteractable>();
        if (i != null) nearby.Remove(i);
    }

    // spot 이 null 이면 숨은 곳에서 나온다.
    public void SetHidden(HideSpot spot)
    {
        currentHide = spot;
        IsHidden = spot != null;
        if (sr) sr.enabled = !IsHidden;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = !IsHidden;
        InputBlockedFrame = Time.frameCount;
    }

    public void TeleportTo(Vector3 pos)
    {
        rb.position = pos;
        transform.position = pos;
        rb.linearVelocity = Vector2.zero;
    }

    // 편지 버프/디버프, 두통용: 몇 초 동안 속도 배율
    public void AddTimedSpeed(float multiplier, float seconds)
    {
        timedMultiplier = multiplier;
        timedUntil = Time.time + seconds;
    }
}
