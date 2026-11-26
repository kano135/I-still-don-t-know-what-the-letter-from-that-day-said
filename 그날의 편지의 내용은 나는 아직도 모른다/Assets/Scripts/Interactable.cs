using UnityEngine;
using UnityEngine.Events;

// 조사할 수 있는 물건. 대사, 필요한 아이템, 주는 아이템, 끝난 뒤 할 일(onInteract)을 정한다.
// 예) 스위치 → onInteract 에 불 켜기 / 문 → 리퍼 필요, onInteract 에 문 없애기
public class Interactable : MonoBehaviour, IInteractable
{
    [TextArea(2, 5)] public string[] lines;

    [Header("필요한 아이템 (비우면 조건 없음)")]
    public string requiredItem;
    [TextArea(2, 5)] public string[] linesWithoutItem;
    public UnityEvent onWithoutItem = new UnityEvent();

    [Header("조사하면 얻는 아이템 (비우면 없음)")]
    public string giveItem;

    [Header("한 번만")]
    public bool onlyOnce;
    [TextArea(2, 5)] public string[] linesAfterUsed;

    [Header("대사가 끝난 뒤 실행")]
    public string sound;                 // GameSound 효과음 이름
    public UnityEvent onInteract = new UnityEvent();

    bool used;

    public void Interact(PlayerController player)
    {
        if (used) { DialogueManager.Show(linesAfterUsed); return; }
        if (!string.IsNullOrEmpty(requiredItem) && !GameState.HasItem(requiredItem))
        {
            DialogueManager.Show(linesWithoutItem, onWithoutItem.Invoke);
            return;
        }
        DialogueManager.Show(lines, () =>
        {
            if (!string.IsNullOrEmpty(giveItem)) GameState.Items.Add(giveItem);
            if (onlyOnce) used = true;
            Sound.Play(sound);
            onInteract.Invoke();
        });
    }
}
