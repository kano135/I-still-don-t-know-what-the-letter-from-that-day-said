using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 금고 속 물건 등: Give() 하면 대사 → 아이템 · 플래그
public class Reward : MonoBehaviour
{
    public string item, flag;
    [TextArea(2, 5)] public string[] lines;
    public UnityEvent onGiven = new UnityEvent();

    public void Give() => DialogueManager.Show(lines, () =>
    {
        if (!string.IsNullOrEmpty(item)) GameState.Items.Add(item);
        if (!string.IsNullOrEmpty(flag)) GameState.Flags.Add(flag);
        Sound.Play("아이템");
        onGiven.Invoke();
    });
}
