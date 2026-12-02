using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// 번호 자물쇠 문. 조사하면 (처음 한 번 회상) → 대사 → 번호 입력 → 맞으면 onUnlocked.
// 비밀번호는 Inspector 의 Password 에서 바꾼다 (지금: 동생 생일 0523).
public class PasswordLock : MonoBehaviour, IInteractable
{
    public string password = "0523";
    [Tooltip("켜면 비밀번호 = 새 게임마다 무작위로 정한 주인공 생일 (MMDD)")]
    public bool useBirthday;
    public string prompt = "비밀번호 네 자리";
    [TextArea(2, 5)] public string[] linesBefore;      // 처음 한 번
    [TextArea(2, 5)] public string[] linesAgain;       // 두 번째부터
    [TextArea(2, 5)] public string[] linesRight;
    [TextArea(2, 5)] public string[] linesWrong;
    [Tooltip("이만큼 틀리면 힌트 대사가 붙는다")]
    public int hintAfter = 2;
    [TextArea(2, 5)] public string[] hintLines;
    public string sound = "문열림";
    public Flashback firstFlashback;   // 처음 조사할 때 먼저 나오는 회상 (끝나면 Ask 로 연결)
    public UnityEvent onUnlocked = new UnityEvent();
    public UnityEvent onWrong = new UnityEvent();

    [TextArea(2, 5)] public string[] linesSolved = { "(이미 열려 있다.)" };
    bool flashed, told, solved;
    int wrong;

    public void Interact(PlayerController player)
    {
        if (solved) { DialogueManager.Show(linesSolved); return; }
        if (firstFlashback && !flashed)
        {
            flashed = true;
            firstFlashback.Play();
            return;
        }
        Ask();
    }

    public void Ask()
    {
        if (useBirthday) password = GameState.Birthday;
        var lines = told ? linesAgain : linesBefore;
        told = true;
        DialogueManager.Show(lines, () => PasswordUI.Ask(prompt, password.Length, Check));
    }

    void Check(string typed)
    {
        if (typed == null) return;   // 취소
        if (typed == password)
        {
            solved = true;
            Sound.Play(sound);
            DialogueManager.Show(linesRight, onUnlocked.Invoke);
            return;
        }
        wrong++;
        onWrong.Invoke();
        var lines = new List<string>(linesWrong ?? new string[0]);
        if (wrong >= hintAfter && hintLines != null) lines.AddRange(hintLines);
        DialogueManager.Show(lines.ToArray());
    }
}
