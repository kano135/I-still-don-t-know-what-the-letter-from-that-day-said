using System;
using System.Collections;
using UnityEngine;

// 마지막 선택 (스테이지5). Play() 하면 대사 → 선택 → 숨은 점수로 엔딩 4개 중 하나 → 제목 화면.
//   편지를 연다   : 마음 >= heartGood → A1, 아니고 자책 >= guiltHigh → A2, 그 밖 → A1
//   돌려준다       : 마음 >= heartGood → B1, 아니고 기억 < memoryLow → B2, 그 밖 → B1
public class EndingChoice : MonoBehaviour, IInteractable
{
    [Serializable]
    public class Ending
    {
        public string id = "A1";
        public string pictureName = "회상7";   // GameArt 그림 이름
        public string music;
        [TextArea(2, 5)] public string[] lines;
    }

    [TextArea(2, 5)] public string[] linesBefore;
    public string question = "마지막 편지…";
    public string openLabel = "편지를 연다";
    public string giveLabel = "편지를 돌려준다 — \"너 가져\"";

    [Header("엔딩 4개")]
    public Ending openGood = new Ending { id = "A1", pictureName = "회상7", music = "엔딩A" };
    public Ending openGuilt = new Ending { id = "A2", pictureName = "END_A2_혼자", music = "엔딩A" };
    public Ending giveGood = new Ending { id = "B1", pictureName = "회상8", music = "엔딩B" };
    public Ending giveForget = new Ending { id = "B2", pictureName = "END_B2_흐릿함", music = "엔딩B" };

    [Header("점수 기준")]
    public int heartGood = 6, guiltHigh = 5, memoryLow = 8;

    [Header("선택지를 띄운 채 가만히 있으면")]
    public float idleSeconds = 10f;
    public string idleLine = "동생: …천천히 해. 기다릴게.";
    public string idleLineIfWaited = "동생: …이번엔 내가 기다릴게. 네가 그랬던 것처럼.";   // 307호에서 "기다려"
    public string waitedFlag = "기다려";

    public string titleScene = "00_Title";

    bool started, chosen;

    public void Interact(PlayerController player) => Play();

    public void Play()
    {
        if (started) return;
        started = true;
        DialogueManager.Show(linesBefore, () =>
        {
            ChoiceUI.Ask(question, openLabel, giveLabel, i => { chosen = true; Run(Pick(i == 0)); });
            StartCoroutine(Idle());
        });
    }

    IEnumerator Idle()
    {
        yield return new WaitForSecondsRealtime(idleSeconds);
        if (!chosen) Subtitle.Show(GameState.Check(waitedFlag) ? idleLineIfWaited : idleLine, 5f);
    }

    Ending Pick(bool open)
    {
        if (GameState.Heart >= heartGood) return open ? openGood : giveGood;
        if (open) return GameState.Guilt >= guiltHigh ? openGuilt : openGood;
        return GameState.Memory < memoryLow ? giveForget : giveGood;
    }

    void Run(Ending e)
    {
        Sound.PlayMusic(e.music);
        var pic = GameArt.Current ? GameArt.Current.FindSprite(e.pictureName) : null;
        FlashbackUI.Play(pic, e.lines, () =>
        {
            SaveSystem.MarkEnding(e.id);
            SaveSystem.Delete();
            Fader.LoadScene(titleScene);
        });
    }
}
