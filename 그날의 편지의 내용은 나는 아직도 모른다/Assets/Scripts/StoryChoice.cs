using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 선택지 하나. 대사 → 질문 → 고른 답의 대사 → 점수/아이템/플래그 → onChosen → (끝나면) onFinished.
// 조사(E)하거나, 밟거나(playOnTouch), 이벤트로 Play().
public class StoryChoice : MonoBehaviour, IInteractable
{
    [Serializable]
    public class Option
    {
        public string label;
        [Tooltip("이 조건일 때만 보인다 (비우면 항상). 예: 별 구슬, 마음>=6, !팔찌")]
        public string showIf;
        [TextArea(2, 5)] public string[] lines;
        [Tooltip("이 조건이면 아래 대사를 더 보여 준다")]
        public string extraIf;
        [TextArea(2, 5)] public string[] extraLines;

        [Header("숨은 점수")]
        public int memory, heart, guilt;

        public string setFlag, giveItem, takeItem;
        public LetterEffect effect;

        [Tooltip("고른 뒤 같은 질문을 다시 (이 답은 빠짐)")]
        public bool askAgain;
        [Tooltip("여러 번 묻는 질문에서 여기서 그만")]
        public bool finish;
        public UnityEvent onChosen = new UnityEvent();
    }

    [Tooltip("이 조건이 아니면 선택 없이 linesIfHidden 만 보여 주고 끝 (비우면 항상)")]
    public string showIf;
    [TextArea(2, 5)] public string[] linesIfHidden;

    [TextArea(2, 5)] public string[] linesBefore;
    public string question;
    public Option[] options;
    [Tooltip("몇 번 물어보는지 (스테이지5 질문은 3)")]
    public int rounds = 1;

    public bool playOnTouch;
    public bool onlyOnce = true;
    [TextArea(2, 5)] public string[] linesAfterUsed;
    public UnityEvent onFinished = new UnityEvent();

    bool used, running;
    int asked;
    readonly HashSet<int> picked = new HashSet<int>();

    public void Interact(PlayerController player) => Play();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (playOnTouch && !used && other.GetComponentInParent<PlayerController>()) Play();
    }

    public void Play()
    {
        if (running) return;
        if (used) { DialogueManager.Show(linesAfterUsed); return; }
        running = true;
        if (!GameState.Check(showIf))
        {
            DialogueManager.Show(linesIfHidden, () => { running = false; onFinished.Invoke(); });
            return;
        }
        DialogueManager.Show(linesBefore, Ask);
    }

    void Ask()
    {
        var shown = new List<int>();
        for (int i = 0; i < options.Length; i++)
            if (!picked.Contains(i) && GameState.Check(options[i].showIf)) shown.Add(i);
        if (shown.Count == 0) { Finish(); return; }

        var labels = new string[shown.Count];
        for (int i = 0; i < shown.Count; i++) labels[i] = options[shown[i]].label;
        ChoiceUI.Ask(question, labels, n => Choose(shown[n]));
    }

    void Choose(int i)
    {
        var o = options[i];
        picked.Add(i);
        GameState.Memory += o.memory;
        GameState.Heart += o.heart;
        GameState.Guilt += o.guilt;
        if (!string.IsNullOrEmpty(o.setFlag)) GameState.Flags.Add(o.setFlag);
        if (!string.IsNullOrEmpty(o.giveItem)) GameState.Items.Add(o.giveItem);
        if (!string.IsNullOrEmpty(o.takeItem)) GameState.Items.Remove(o.takeItem);

        var lines = new List<string>(o.lines ?? new string[0]);
        if (!string.IsNullOrEmpty(o.extraIf) && GameState.Check(o.extraIf) && o.extraLines != null) lines.AddRange(o.extraLines);

        DialogueManager.Show(lines.ToArray(), () =>
        {
            if (o.effect != LetterEffect.None) Letter.ApplyEffect(o.effect, PlayerController.Instance);
            o.onChosen.Invoke();
            if (o.askAgain) { Ask(); return; }
            asked++;
            if (!o.finish && asked < rounds) Ask();
            else Finish();
        });
    }

    void Finish()
    {
        running = false;
        if (onlyOnce) used = true;
        else { picked.Clear(); asked = 0; }
        onFinished.Invoke();
    }
}
