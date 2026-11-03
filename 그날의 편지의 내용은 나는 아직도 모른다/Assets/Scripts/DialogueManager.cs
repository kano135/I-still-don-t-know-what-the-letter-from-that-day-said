using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 화면 아래 대화창. 글자가 한 자씩 나오고 E/Space/Enter 로 넘긴다.
public class DialogueManager : MonoBehaviour
{
    static DialogueManager inst;
    public static bool IsOpen => inst != null && inst.panel.activeSelf;

    public GameObject panel;
    public TMP_Text text;
    public float charsPerSecond = 40f;

    string[] lines;
    int index, openedFrame;
    float shown;
    Action onDone;

    void Awake()
    {
        inst = this;
        panel.SetActive(false);
    }

    public static void Show(string[] lines, Action onDone = null)
    {
        if (lines == null || lines.Length == 0) { onDone?.Invoke(); return; }
        inst.lines = lines;
        inst.index = 0;
        inst.onDone = onDone;
        inst.openedFrame = Time.frameCount;
        inst.panel.SetActive(true);
        inst.StartLine();
    }

    void StartLine()
    {
        text.text = GameState.Fill(lines[index]);
        text.maxVisibleCharacters = 0;
        shown = 0;
    }

    void Update()
    {
        if (!panel.activeSelf) return;
        int total = text.text.Length;
        shown = Mathf.Min(total, shown + Time.deltaTime * charsPerSecond);
        text.maxVisibleCharacters = (int)shown;

        if (Time.frameCount == openedFrame) return;
        var kb = Keyboard.current;
        if (kb == null || !(kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) return;

        if (shown < total) { shown = total; return; }   // 먼저 누르면 한 번에 다 보여주기
        if (++index < lines.Length) { StartLine(); return; }

        panel.SetActive(false);
        PlayerController.InputBlockedFrame = Time.frameCount;
        var done = onDone;
        onDone = null;
        done?.Invoke();
    }
}
