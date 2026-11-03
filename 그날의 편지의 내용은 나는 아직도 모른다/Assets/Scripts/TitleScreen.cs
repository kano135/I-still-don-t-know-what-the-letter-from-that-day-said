using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 제목 화면: 닉네임 입력, 새로 시작, 이어하기, 본 엔딩 표시.
public class TitleScreen : MonoBehaviour
{
    public TMP_InputField nicknameInput;
    public Button startButton, continueButton;
    public TMP_Text endingsText;
    public string firstScene = "01_Stage1_Hospital";
    public string music = "제목";

    void Start()
    {
        Time.timeScale = 1;
        nicknameInput.characterLimit = 10;
        continueButton.gameObject.SetActive(SaveSystem.HasSave);
        startButton.onClick.AddListener(StartGame);
        continueButton.onClick.AddListener(SaveSystem.Load);
        endingsText.text = string.Join("    ",
            Seen("A1", "깨어난 쪽"), Seen("A2", "혼자 깨어난 쪽"), Seen("B1", "남겨진 쪽"), Seen("B2", "끝내 열지 않은 쪽"));
        Sound.PlayMusic(music);
    }

    static string Seen(string id, string name) => id + " " + (SaveSystem.SawEnding(id) ? name : "???");

    void StartGame()
    {
        string n = nicknameInput.text.Trim();
        GameState.Reset(n.Length > 0 ? n : "플레이어");
        SaveSystem.Delete();
        SaveSystem.PendingPosition = null;
        Fader.LoadScene(firstScene);
    }
}
