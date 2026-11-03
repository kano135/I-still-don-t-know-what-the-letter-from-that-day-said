using System.Collections.Generic;

// 게임 전체에서 공유하는 상태. 스테이지(씬)가 바뀌어도 유지된다.
public static class GameState
{
    public static string Nickname = "플레이어";
    public static readonly HashSet<string> Items = new HashSet<string>();
    public static readonly HashSet<string> Flags = new HashSet<string>();
    public static readonly List<string> ReadLetters = new List<string>();

    // 숨은 점수 (플레이어에게 안 보임). 엔딩 4개를 고르는 데 쓴다.
    public static int Memory, Heart, Guilt;   // 기억, 마음, 자책

    public static bool HasItem(string id) => !string.IsNullOrEmpty(id) && Items.Contains(id);

    // 대사/편지 속 "(닉네임)" 을 플레이어 이름으로 바꾼다.
    public static string Fill(string text) => text == null ? "" : text.Replace("(닉네임)", Nickname);

    public static void Reset(string nickname)
    {
        Nickname = nickname;
        Items.Clear();
        Flags.Clear();
        ReadLetters.Clear();
        Memory = Heart = Guilt = 0;
    }

    // 조건 글: 비우면 항상 참. "팔찌" (아이템/플래그), "!팔찌" (없을 때), "마음>=6", "기억<8",
    // "안읽은편지" (안 연 편지가 하나라도), "A|B" (둘 중 하나).
    public static bool Check(string cond)
    {
        if (string.IsNullOrWhiteSpace(cond)) return true;
        if (cond.Contains("|"))
        {
            foreach (var part in cond.Split('|')) if (Check(part)) return true;
            return false;
        }
        cond = cond.Trim();
        if (cond.StartsWith("!")) return !Check(cond.Substring(1));
        foreach (var op in new[] { ">=", "<" })
        {
            int at = cond.IndexOf(op);
            if (at < 0) continue;
            int score = Score(cond.Substring(0, at).Trim());
            int n = int.Parse(cond.Substring(at + op.Length).Trim());
            return op == ">=" ? score >= n : score < n;
        }
        if (cond == "안읽은편지")
        {
            foreach (var f in Flags) if (f.StartsWith("안읽은편지:")) return true;
            return false;
        }
        return Items.Contains(cond) || Flags.Contains(cond);
    }

    static int Score(string name) => name == "기억" ? Memory : name == "마음" ? Heart : name == "자책" ? Guilt : 0;
}

// E 키로 조사할 수 있는 모든 것.
public interface IInteractable
{
    void Interact(PlayerController player);
}

public enum LetterEffect { None, HealOne, SpeedUp, Headache, GetFlashlight, HealAll }
