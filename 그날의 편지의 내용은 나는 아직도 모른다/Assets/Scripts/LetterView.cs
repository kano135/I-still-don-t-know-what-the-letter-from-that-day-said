using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 편지 읽는 화면. E/Space/Esc 로 닫는다.
public class LetterView : MonoBehaviour
{
    static LetterView inst;
    public static bool IsOpen => inst != null && inst.panel.activeSelf;

    public GameObject panel;
    public TMP_Text title;
    public TMP_Text body;

    Action onClose;
    int openedFrame;

    void Awake()
    {
        inst = this;
        panel.SetActive(false);
    }

    public static void Show(string title, string body, Action onClose)
    {
        inst.title.text = GameState.Fill(title);
        inst.body.text = GameState.Fill(body);
        inst.onClose = onClose;
        inst.openedFrame = Time.frameCount;
        inst.panel.SetActive(true);
    }

    void Update()
    {
        if (!panel.activeSelf || Time.frameCount == openedFrame) return;
        var kb = Keyboard.current;
        if (kb == null || !(kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) return;
        CloseNow();
    }

    public static void CloseNow()
    {
        if (!IsOpen || Time.frameCount == inst.openedFrame) return;
        inst.panel.SetActive(false);
        PlayerController.InputBlockedFrame = Time.frameCount;
        var cb = inst.onClose;
        inst.onClose = null;
        cb?.Invoke();
    }
}
