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

    // 대사/편지 속 "(닉네임)" 과 사람마다 다른 숫자({생일월} {생일일} {생일MMDD} {대기번호}…)를 바꾼다.
    public static string Fill(string text)
    {
        if (text == null) return "";
        if (text.IndexOf('{') >= 0)
        {
            string b = Birthday;
            int wait = int.Parse(Random("대기번호", 1200, 1990));
            text = text.Replace("{생일MMDD}", b).Replace("{생일월}", int.Parse(b.Substring(0, 2)).ToString())
                       .Replace("{생일일}", int.Parse(b.Substring(2)).ToString())
                       .Replace("{대기번호 - 2}", (wait - 2).ToString()).Replace("{대기번호 - 1}", (wait - 1).ToString())
                       .Replace("{대기번호}", wait.ToString());
        }
        return text.Replace("(닉네임)", Nickname);
    }

    // 새 게임마다 무작위로 정해 플래그로 저장 (저장 파일에 같이 남는다) → 공략 번호를 따라 해도 안 열림
    public static string Birthday
    {
        get
        {
            foreach (var f in Flags) if (f.StartsWith("생일:")) return f.Substring(3);
            var rng = new System.Random();
            int m = rng.Next(1, 13), d = rng.Next(1, 29);
            string v = m.ToString("00") + d.ToString("00");
            Flags.Add("생일:" + v);
            return v;
        }
    }

    public static string Random(string key, int min, int max)
    {
        foreach (var f in Flags) if (f.StartsWith(key + ":")) return f.Substring(key.Length + 1);
        string v = new System.Random().Next(min, max).ToString();
        Flags.Add(key + ":" + v);
        return v;
    }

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
