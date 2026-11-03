using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 선택지 창 (최대 6개). 숫자키 1~6 또는 마우스 클릭.
public class ChoiceUI : MonoBehaviour
{
    static ChoiceUI inst;
    public static bool IsOpen => inst != null && inst.panel.activeSelf;

    public GameObject panel;
    public TMP_Text question;
    public Button[] buttons;
    public TMP_Text[] labels;

    Action<int> onPick;
    int openedFrame, count;

    static readonly Key[] Digits = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6 };
    static readonly Key[] Numpad = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6 };

    void Awake()
    {
        inst = this;
        panel.SetActive(false);
        for (int i = 0; i < buttons.Length; i++)
        {
            int n = i;
            buttons[i].onClick.AddListener(() => Pick(n));
        }
    }

    public static void Ask(string q, string a, string b, Action<int> onPick) => Ask(q, new[] { a, b }, onPick);

    public static void Ask(string q, string[] options, Action<int> onPick)
    {
        inst.question.text = GameState.Fill(q);
        inst.count = Mathf.Min(options.Length, inst.buttons.Length);
        for (int i = 0; i < inst.buttons.Length; i++)
        {
            bool on = i < inst.count;
            inst.buttons[i].gameObject.SetActive(on);
            if (on) inst.labels[i].text = (i + 1) + ". " + GameState.Fill(options[i]);
        }
        inst.onPick = onPick;
        inst.openedFrame = Time.frameCount;
        inst.panel.SetActive(true);
    }

    void Update()
    {
        if (!panel.activeSelf || Time.frameCount == openedFrame) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        for (int i = 0; i < count; i++)
            if (kb[Digits[i]].wasPressedThisFrame || kb[Numpad[i]].wasPressedThisFrame) { Pick(i); return; }
    }

    void Pick(int i)
    {
        if (!panel.activeSelf || i >= count) return;
        panel.SetActive(false);
        PlayerController.InputBlockedFrame = Time.frameCount;
        var cb = onPick;
        onPick = null;
        cb?.Invoke(i);
    }
}
