using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Esc: 일시정지 (계속하기 / 제목으로).
public class PauseMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public GameObject panel;
    public Button resumeButton, titleButton;
    public string titleScene = "00_Title";

    void Awake()
    {
        IsOpen = false;
        panel.SetActive(false);
        resumeButton.onClick.AddListener(Close);
        titleButton.onClick.AddListener(() => { Close(); Fader.LoadScene(titleScene); });
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;
        if (IsOpen) Close();
        else if (!DialogueManager.IsOpen && !LetterView.IsOpen && !ChoiceUI.IsOpen && !PasswordUI.IsOpen && Time.frameCount > PlayerController.InputBlockedFrame) Open();
    }

    void Open()
    {
        IsOpen = true;
        panel.SetActive(true);
        Time.timeScale = 0;
    }

    void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        Time.timeScale = 1;
        PlayerController.InputBlockedFrame = Time.frameCount;
    }

    void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1;
    }
}
