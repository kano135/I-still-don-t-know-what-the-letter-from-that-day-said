using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 시연 영상용 자동 플레이. 실행 인자 -autoplay 일 때만 켜진다 (평소 게임에는 영향 없음).
// 키보드 입력을 흉내 내서 실제 플레이처럼 걷고·살펴보고·숨고·손잡는다. -capture <폴더> 면 프레임을 jpg 로 저장.
// 순서: 제목 → 프롤로그 → 1장 일부(불 켜기 경고·숨기·할아버지·생일 비번·오빠) → 대기실(손잡기·스위치 3개)
public class Autopilot : MonoBehaviour
{
    public static bool Active { get; private set; }

    readonly HashSet<Key> held = new HashSet<Key>();
    Key tap = Key.None; int tapFrame;
    string captureDir; int frameNo;
    TMP_Text caption;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var args = System.Environment.GetCommandLineArgs();
        if (System.Array.IndexOf(args, "-autoplay") < 0) return;
        var go = new GameObject("자동 플레이");
        DontDestroyOnLoad(go);
        var ap = go.AddComponent<Autopilot>();
        int i = System.Array.IndexOf(args, "-capture");
        if (i >= 0 && i + 1 < args.Length) { ap.captureDir = args[i + 1]; Directory.CreateDirectory(ap.captureDir); Time.captureFramerate = 30; }
        Active = true;
    }

    void Start()
    {
        MakeCaption();
        StartCoroutine(Run());
        StartCoroutine(Watchdog());
        if (captureDir != null) StartCoroutine(Capture());
    }

    // ───── 키 흉내 ─────
    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        var keys = new List<Key>(held);
        if (tap != Key.None)
        {
            // 3프레임 누르고 2프레임 뗀다 (한 프레임만 누르면 눌림과 뗌이 한 번에 처리돼 놓칠 때가 있음)
            if (tapFrame < 3) keys.Add(tap);
            if (++tapFrame >= 5) tap = Key.None;
        }
        InputSystem.QueueStateEvent(kb, new KeyboardState(keys.ToArray()));
    }

    // E/Space/Enter 는 키 흉내 대신 게임 함수를 바로 부른다 (키 한 번 누름을 놓치는 일이 있어서). 걷기만 화살표 키 흉내.
    IEnumerator Tap(Key k)
    {
        if (k == Key.E)
        {
            if (LetterView.IsOpen) LetterView.CloseNow();
            else if (DialogueManager.IsOpen) DialogueManager.Next();
            else if (PlayerController.Instance)
            {
                // 대화가 막 닫힌 프레임에는 입력이 막혀 있으니, 창이 안 열리면 몇 번 다시 시도
                for (int i = 0; i < 4; i++)
                {
                    yield return Wait(0.25f);
                    bool hiddenBefore = PlayerController.Instance.IsHidden;
                    PlayerController.Instance.InteractNow();
                    yield return null; yield return null;
                    if (DialogueManager.IsOpen || LetterView.IsOpen || PasswordUI.IsOpen || PlayerController.Instance.IsHidden != hiddenBefore) break;
                }
            }
            yield break;
        }
        if (k == Key.Space)
        {
            var h = PlayerController.Instance ? PlayerController.Instance.GetComponent<HandHold>() : null;
            if (h) h.Toggle();
            yield return null; yield return null;
            yield break;
        }
        while (tap != Key.None) yield return null;
        tap = k; tapFrame = 0;
        while (tap != Key.None) yield return null;
    }

    IEnumerator Wait(float s) { for (float t = 0; t < s; t += Time.deltaTime) yield return null; }

    // 대화창·편지 화면이 닫힐 때까지 넘긴다 (한 줄 읽을 시간 주기)
    IEnumerator Advance(float perLine = 1.1f)
    {
        yield return Wait(0.3f);
        int guard = 0;
        while ((DialogueManager.IsOpen || LetterView.IsOpen) && guard++ < 200)
        {
            yield return Wait(LetterView.IsOpen ? 2.8f : perLine);
            if (DialogueManager.IsOpen) { DialogueManager.Next(); yield return null; }
            else if (LetterView.IsOpen) { LetterView.CloseNow(); yield return null; }
            yield return Wait(0.15f);
        }
    }

    IEnumerator TypeDigits(string digits)
    {
        foreach (char c in digits)
        {
            InputSystem.QueueTextEvent(Keyboard.current, c);   // 화면에 한 자씩 보이게 (안 보여도 아래에서 제출)
            yield return Wait(0.35f);
        }
        yield return Wait(0.4f);
        PasswordUI.Submit(digits);
    }

    // ───── 찾기·걷기 ─────
    // 이름이 같은 게 여럿이면 주인공에게 가장 가까운 것
    static GameObject Find(string name)
    {
        GameObject best = null; float bd = float.MaxValue;
        Vector2 me = PlayerController.Instance ? (Vector2)PlayerController.Instance.transform.position : Vector2.zero;
        foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (t.name != name) continue;
            float d = Vector2.Distance(me, t.position);
            if (d < bd) { bd = d; best = t.gameObject; }
        }
        return best;
    }

    Vector2 Me => PlayerController.Instance.transform.position;

    // 목표 물건 옆의 걸을 수 있는 칸
    static Vector2 Beside(Vector2 target, Vector2 from, bool solid = true)
    {
        var g = MapGrid.Instance;
        if (!g) return target;
        var c = g.Cell(target);
        if (!solid && g.Walkable(c)) return g.Center(c);   // 밟을 수 있는 물건(편지·아이템)은 그 칸 위로
        Vector2 best = target; float bd = float.MaxValue;
        foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.zero })
        {
            var n = c + d;
            if (!g.Walkable(n)) continue;
            var p = g.Center(n);
            float dist = Vector2.Distance(p, from);
            if (dist < bd) { bd = dist; best = p; }
        }
        return best;
    }

    IEnumerator WalkTo(string name, float stop = 0.35f, HandHold hand = null, Transform buddy = null)
    {
        var go = Find(name);
        if (!go) { Debug.LogWarning("[자동 플레이] 못 찾음: " + name); yield break; }
        bool solid = false;
        foreach (var col in go.GetComponents<Collider2D>()) if (!col.isTrigger) solid = true;
        yield return WalkToPos(go.transform.position, stop, hand, buddy, solid);
    }

    IEnumerator WalkToPos(Vector2 target, float stop = 0.35f, HandHold hand = null, Transform buddy = null, bool solid = true)
    {
        var goal = Beside(target, Me, solid);
        float t = 0;
        while (Vector2.Distance(Me, goal) > stop && t < 40f)
        {
            if (DialogueManager.IsOpen || LetterView.IsOpen) { PlayerController.AutoMove = Vector2.zero; yield return Advance(); continue; }
            if (hand && buddy && buddy.gameObject.activeInHierarchy && !hand.Holding)
            {
                // 온기가 떨어져 손이 풀렸다 → 멈춰서 다시 차기를 기다렸다가, 귀신에게 돌아가 다시 잡는다
                PlayerController.AutoMove = Vector2.zero;
                SetCaption("온기가 다 떨어지면 손이 풀린다 → 숨어서 다시 채우기");
                while (hand.Warmth < 0.95f) yield return null;
                yield return WalkToPos(buddy.position, 0.6f);
                yield return Tap(Key.Space);
                SetCaption("다시 손을 잡고 → 천천히 이동");
            }
            var g = MapGrid.Instance;
            Vector2 next = g ? g.NextStep(Me, goal) : goal;
            Vector2 d = next - Me;
            PlayerController.AutoMove = new Vector2(d.x > 0.08f ? 1 : d.x < -0.08f ? -1 : 0, d.y > 0.08f ? 1 : d.y < -0.08f ? -1 : 0);
            t += Time.deltaTime;
            yield return null;
        }
        PlayerController.AutoMove = Vector2.zero;
        if (t >= 40f) PlayerController.Instance.TeleportTo(goal);   // 막히면 옆으로 옮겨 둔다 (시연용)
        yield return Wait(0.2f);
    }

    IEnumerator Use(string name, float stop = 0.35f)
    {
        yield return WalkTo(name, stop);
        yield return Tap(Key.E);
        yield return Advance();
    }

    IEnumerator Scene(string name)
    {
        float t = 0;
        while (SceneManager.GetActiveScene().name != name || PlayerController.Instance == null || Fader.IsFading)
        {
            t += Time.deltaTime;
            if (t > 15f) { Debug.LogWarning("[자동 플레이] 장면 강제 이동: " + name); Fader.LoadScene(name); t = -30f; }
            yield return null;
        }
        yield return Wait(0.8f);
    }

    // ───── 시연 순서 ─────
    IEnumerator Run()
    {
        yield return Wait(1.5f);
        SetCaption("새로 시작 · 이름: 하은");
        GameState.Reset("하은");
        SaveSystem.Delete();
        Fader.LoadScene("10_Prologue");

        // 프롤로그
        yield return Scene("10_Prologue");
        SetCaption("프롤로그 「잠긴 방」 — 기억을 잃고 깨어난다");
        yield return Advance();
        SetCaption("방을 살펴본다");
        yield return Use("의자");
        yield return Use("거울");
        yield return Use("잠긴 문");
        SetCaption("지워진 서류 더미 — 이름 하나만 남아 있다");
        yield return Use("서류 더미");
        SetCaption("서류 뒤에 숨겨진 망치");
        yield return Use("망치");
        SetCaption("망치로 문을 부순다");
        yield return Use("잠긴 문");
        yield return WalkTo("출구", 0.05f);
        PlayerController.AutoMove = Vector2.down; yield return Wait(1f); PlayerController.AutoMove = Vector2.zero;

        // 1장
        yield return Scene("11_Chapter1");
        SetCaption("1장 「이름」 — 대기 병동 3층");
        yield return Advance();
        yield return Use("안내판");
        SetCaption("잿벌레가 기록을 먹고 있다 → 불을 켜야 읽힌다");
        yield return Use("잿벌레");
        SetCaption("불 켜기 — 잘 보이지만 귀신이 모인다 (가슴 뚫린 귀신의 손짓 경고)");
        yield return Use("전등 스위치 q");
        SetCaption("귀신이 불빛을 보고 온다 → 사물함에 숨기");
        yield return WalkTo("사물함", 0.35f);
        yield return Tap(Key.E);
        yield return Wait(6f);
        yield return Tap(Key.E);
        SetCaption("기록 조각 읽기");
        yield return Use("기록 조각 1");

        SetCaption("302호 — 기록이 다 먹히면 사람은 귀신이 된다");
        var scene302 = Find("귀신이 되는 사람");
        if (scene302) { yield return WalkToPos(scene302.transform.position, 0.6f); yield return Advance(1.3f); }

        SetCaption("(시연: 간호사실·샤워실 단서는 건너뜀) 처치실 보관함 — 비밀번호 = 내 생일 (사람마다 다름)");
        var box = Find("기록 보관함");
        if (box) PlayerController.Instance.TeleportTo(Beside(box.transform.position, (Vector2)box.transform.position + Vector2.down));
        yield return Wait(0.6f);
        yield return Tap(Key.E);
        yield return Advance();
        yield return Wait(0.5f);
        if (PasswordUI.IsOpen) yield return TypeDigits(GameState.Birthday);
        yield return Advance();
        SetCaption("일기 — 지워진 글자 ■■ 는 누구일까");
        yield return Use("일기 1");
        SetCaption("간호 기록 — 심장 이식 대기번호. 그리고 불이 꺼진다");
        yield return Use("간호 기록");
        SetCaption("복도 끝 — 가슴이 뚫린 귀신");
        var man = Find("가슴 뚫린 귀신");
        if (man) yield return WalkToPos(man.transform.position + Vector3.left * 1.5f, 0.6f);
        yield return Advance(1.3f);

        // 대기실 · 첫 보스
        yield return Scene("12_WaitingRoom");
        SetCaption("끝없는 대기실 — 번호를 부르면 끌려간다");
        yield return Advance(1.2f);
        var hand = PlayerController.Instance.GetComponent<HandHold>();
        var buddy = Find("가슴 뚫린 귀신");
        SetCaption("손잡기(Space) — 귀신들이 못 본다. 대신 천천히, 온기 게이지가 준다");
        if (buddy) yield return WalkToPos(buddy.transform.position, 0.6f);
        yield return Tap(Key.Space);
        SetCaption("왼쪽 전원 스위치로");
        yield return WalkTo("전원 스위치 x", 0.35f, hand, buddy ? buddy.transform : null);
        yield return Tap(Key.Space);   // 손을 놓고 조작
        yield return Tap(Key.E);
        yield return Advance();
        SetCaption("오른쪽 전원 스위치로 (다시 손잡기)");
        if (buddy && buddy.activeInHierarchy) { yield return WalkToPos(buddy.transform.position, 0.6f); yield return Tap(Key.Space); }
        yield return WalkTo("전원 스위치 y", 0.35f, hand, buddy ? buddy.transform : null);
        yield return Tap(Key.Space);
        yield return Tap(Key.E);
        yield return Advance(1.2f);
        SetCaption("이제 혼자 — 마지막 스위치");
        yield return Use("전원 스위치 z");
        SetCaption("1장 끝 — 「너… 누구야.」");
        yield return Wait(3f);
        Application.Quit();
    }

    // 어디서 막혀도 12분(게임 시간) 뒤엔 끝낸다
    IEnumerator Watchdog()
    {
        yield return Wait(720f);
        Debug.LogWarning("[자동 플레이] 시간 초과로 종료");
        Application.Quit();
    }

    // ───── 자막 · 녹화 ─────
    void MakeCaption()
    {
        var canvas = new GameObject("시연 자막", typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var sc = canvas.GetComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1280, 720);
        DontDestroyOnLoad(canvas.gameObject);
        var bg = new GameObject("배경", typeof(Image)).GetComponent<Image>();
        bg.transform.SetParent(canvas.transform, false);
        bg.color = new Color(0, 0, 0, 0.55f);
        var r = bg.rectTransform; r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0.5f, 1);
        r.sizeDelta = new Vector2(0, 46); r.anchoredPosition = Vector2.zero;
        caption = new GameObject("글", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        caption.transform.SetParent(bg.transform, false);
        if (GameArt.Current && GameArt.Current.font) caption.font = GameArt.Current.font;
        caption.fontSize = 22; caption.alignment = TextAlignmentOptions.Center; caption.color = new Color(1f, 0.9f, 0.7f);
        var cr = caption.rectTransform; cr.anchorMin = Vector2.zero; cr.anchorMax = Vector2.one; cr.offsetMin = cr.offsetMax = Vector2.zero;
    }

    void SetCaption(string s) { if (caption) caption.text = "▶ " + s; Debug.Log("[자동 플레이] " + s); }

    IEnumerator Capture()
    {
        var eof = new WaitForEndOfFrame();
        while (true)
        {
            yield return eof;
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(captureDir, $"f{frameNo++:00000}.jpg"), tex.EncodeToJPG(88));
            Destroy(tex);
        }
    }
}
