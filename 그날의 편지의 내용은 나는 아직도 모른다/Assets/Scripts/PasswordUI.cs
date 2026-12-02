using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 번호 자물쇠 입력창. 숫자키로 입력, Backspace 지우기, Enter 확인, Esc 취소.
public class PasswordUI : MonoBehaviour
{
    static PasswordUI inst;
    public static bool IsOpen => inst != null && inst.panel.activeSelf;

    public GameObject panel;
    public TMP_Text prompt, display;

    Action<string> onDone;   // 취소하면 null
    string typed = "";
    int length, openedFrame;

    void Awake()
    {
        inst = this;
        panel.SetActive(false);
    }

    void OnEnable()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput += OnChar;
    }

    void OnDisable()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput -= OnChar;
    }

    public static void Ask(string question, int digits, Action<string> onDone)
    {
        inst.prompt.text = GameState.Fill(question);
        inst.length = digits;
        inst.typed = "";
        inst.onDone = onDone;
        inst.openedFrame = Time.frameCount;
        inst.panel.SetActive(true);
        inst.Refresh();
    }

    void OnChar(char c)
    {
        if (!panel.activeSelf || Time.frameCount == openedFrame || !char.IsDigit(c) || typed.Length >= length) return;
        typed += c;
        Sound.Play("조사");
        Refresh();
    }

    void Update()
    {
        if (!panel.activeSelf || Time.frameCount == openedFrame) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.backspaceKey.wasPressedThisFrame && typed.Length > 0) { typed = typed.Substring(0, typed.Length - 1); Refresh(); }
        else if ((kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) && typed.Length == length) Close(typed);
        else if (kb.escapeKey.wasPressedThisFrame) Close(null);
    }

    public static void Submit(string digits) { if (IsOpen) inst.Close(digits); }

    void Refresh()
    {
        var s = "";
        for (int i = 0; i < length; i++) s += (i < typed.Length ? typed[i].ToString() : "_") + " ";
        display.text = s.TrimEnd();
    }

    void Close(string result)
    {
        panel.SetActive(false);
        PlayerController.InputBlockedFrame = Time.frameCount;
        var cb = onDone;
        onDone = null;
        cb?.Invoke(result);
    }
}
