using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// 유니티 위쪽 메뉴 "남겨진편지".
// - 모든 장면 만들기: 제목 화면, 스테이지 1~5, 테스트 방을 만든다. 이미 있는 장면은 건드리지 않는다.
// - 다시 만들기: 장면 하나를 처음 상태로 다시 만든다 (그 장면에서 고친 내용은 사라짐).
// 그림 세트(GameArt), 소리 세트(GameSound), 타일은 이미 있으면 덮어쓰지 않는다.
public static partial class StageBuilder
{
    const string ArtPath = "Assets/Resources/GameArt.asset";
    const string SoundPath = "Assets/Resources/GameSound.asset";
    const string PlaceholderPath = "Assets/Art/Placeholder/square.png";
    const string ConeMatPath = "Assets/Art/Placeholder/VisionCone.mat";
    const string FloorTilePath = "Assets/Art/Tiles/Floor.asset";
    const string WallTilePath = "Assets/Art/Tiles/Wall.asset";
    const string TitleScene = "00_Title";

    static readonly string[] SceneOrder =
        { TitleScene, "10_Prologue", "11_Chapter1", "12_WaitingRoom", "01_Stage1_Hospital", "01b_Hospital_2F", "01c_Hospital_1F", "02_Stage2_Annex", "03_Stage3_Mall", "04_Stage4_ThatDay", "05_Stage5_Choice", "99_TestRoom" };

    static readonly string[] CharacterNames = { "주인공", "경비원", "괴물", "동생", "길 안내하는 남자" };
    static readonly string[] ItemNames =
    {
        "문", "열쇠", "편지", "쪽지", "붕대", "사물함", "전등 스위치", "느낌표", "핏자국",
        "그림", "소파", "책상", "안경", "시체", "떨어진 책", "리퍼", "나무", "손전등",
        "침대", "식탁", "진열대", "강아지 인형", "여자아이 옷",
        "하트", "빈 하트", "대화창", "편지지", "배터리", "제목 배경",
        "회상1", "회상2", "회상3", "회상4", "회상5", "회상6", "회상7", "회상8",
    };
    static readonly string[] EffectNames = { "조사", "아이템", "문열림", "스위치", "편지", "피격", "발각", "숨기", "회상", "손전등", "괴물", "두통" };
    static readonly string[] MusicNames = { "제목", "병원", "바깥", "상가", "그날", "진실", "엔딩A", "엔딩B" };

    // ═════════════ 메뉴 ═════════════

    [MenuItem("남겨진편지/모든 장면 만들기 (없는 장면만)", priority = 0)]
    public static void BuildMissing()
    {
        Prepare();
        if (!File.Exists(PathOf(TitleScene))) BuildTitle();
        foreach (var s in Specs())
            if (!File.Exists(PathOf(s.Name))) BuildScene(s);
        RegisterScenes();
        EditorSceneManager.OpenScene(PathOf(TitleScene));
        Debug.Log("[남겨진편지] 장면 만들기 완료");
    }

    [MenuItem("남겨진편지/다시 만들기/00 제목 화면")] static void R0() => Rebuild(TitleScene);
    [MenuItem("남겨진편지/다시 만들기/10 새 스토리 프롤로그")] static void R10() => Rebuild("10_Prologue");
    [MenuItem("남겨진편지/다시 만들기/11 새 스토리 1장")] static void R11() => Rebuild("11_Chapter1");
    [MenuItem("남겨진편지/다시 만들기/12 새 스토리 대기실")] static void R12() => Rebuild("12_WaitingRoom");
    [MenuItem("남겨진편지/다시 만들기/01 스테이지1 폐병원 3층")] static void R1() => Rebuild("01_Stage1_Hospital");
    [MenuItem("남겨진편지/다시 만들기/01b 폐병원 2층")] static void R1b() => Rebuild("01b_Hospital_2F");
    [MenuItem("남겨진편지/다시 만들기/01c 폐병원 1층")] static void R1c() => Rebuild("01c_Hospital_1F");
    [MenuItem("남겨진편지/다시 만들기/02 스테이지2 별관과 나무")] static void R2() => Rebuild("02_Stage2_Annex");
    [MenuItem("남겨진편지/다시 만들기/03 스테이지3 상가")] static void R3() => Rebuild("03_Stage3_Mall");
    [MenuItem("남겨진편지/다시 만들기/04 스테이지4 그날")] static void R4() => Rebuild("04_Stage4_ThatDay");
    [MenuItem("남겨진편지/다시 만들기/05 스테이지5 선택")] static void R5() => Rebuild("05_Stage5_Choice");
    [MenuItem("남겨진편지/다시 만들기/99 테스트 방")] static void R99() => Rebuild("99_TestRoom");

    // 명령줄 테스트용: 전부 새로 만든다.
    public static void BuildAllForTest()
    {
        Prepare();
        BuildTitle();
        foreach (var s in Specs()) BuildScene(s);
        RegisterScenes();
    }

    static void Rebuild(string name)
    {
        if (File.Exists(PathOf(name)) && !Application.isBatchMode &&
            !EditorUtility.DisplayDialog("다시 만들기", name + " 장면을 처음 상태로 다시 만들까요?\n이 장면에서 고친 대사/배치는 사라집니다.\n(그림 세트, 소리 세트, 다른 장면은 그대로)", "다시 만들기", "취소"))
            return;
        Prepare();
        if (name == TitleScene) BuildTitle();
        else BuildScene(Specs().First(s => s.Name == name));
        RegisterScenes();
    }

    static string PathOf(string scene) => "Assets/Scenes/" + scene + ".unity";

    static void RegisterScenes()
    {
        var list = SceneOrder.Where(n => File.Exists(PathOf(n))).Select(n => new EditorBuildSettingsScene(PathOf(n), true)).ToList();
        foreach (var s in EditorBuildSettings.scenes)
            if (!list.Any(x => x.path == s.path)) list.Add(s);
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets();
    }

    // ═════════════ 스테이지 내용 ═════════════
    // 지도 글자:  # 벽   . 바닥   (빈칸) 아무것도 없음   P 주인공   C 체크포인트   L 사물함(숨기)
    //            G/V 경비원(가로/세로 순찰)   X/Y 괴물(가로/세로)   D 문   B 붕대   s 전등 스위치
    //            E 출구(다음 스테이지)   1~9 길 안내하는 남자가 차례로 서는 자리
    //            그 밖의 글자는 스테이지마다 따로 정한다 (아래 Custom).

    class Spec
    {
        public string Name, Music, Next;
        public string[] Map, Intro;
        public float Dark = 0.6f, LightOn = 0.6f, PlayerLight = 2.5f;
        public bool Bleeding, Headache;
        public Func<char, Vector2, bool> Custom;   // true = 직접 처리함
        public Func<int, int, string> TileAt;      // 칸마다 다른 타일 시트 (null = 장면 기본)
        public Func<StoryChoice> IntroChoice;      // 시작 대사 바로 뒤 선택지
        public Action After;
    }

    static IEnumerable<Spec> Specs()
    {
        yield return Prologue();
        yield return Chapter1();
        yield return WaitingRoom();
        yield return Hospital3F();
        yield return Hospital2F();
        yield return Hospital1F();
        yield return Stage2();
        yield return Stage3();
        yield return Stage4();
        yield return Stage5();
        yield return TestRoom();
    }

    static Spec Stage1() => new Spec
    {
        Name = "01_Stage1_Hospital", Music = "병원", Next = "02_Stage2_Annex",
        Dark = 0.02f, LightOn = 0.45f, Bleeding = true,
        TileAt = (r, c) => r <= 10 && c <= 14 ? "TILE_01_어두운방" : null,
        Map = new[]
        {
            "############################################################",
            "#|.p..w..y..[.#$$..!..&$#=.=.=.=.L#?.i......?.#$.$$$.$$$.$$#",
            "#............]#.........#.........#...........#$.....$...b$#",
            "#(.....t......#^.......L#.........#+++...+++..#$.$$$.$.$$$$#",
            "#).f........g.#.........#!.......a#...........#$.$...$...L$#",
            "#....d........#...B.....#.........#+++...+++.C#$.$.$$$$$.$$#",
            "#.s......x....#.........#=.=...=.=#...........#$...$.....$$#",
            "#.........c...#^...!...^#.........#...L.......#$$$.$.$$$..$#",
            "#..P..k......]#.........#~......%.#...........#~.....$h...$#",
            "#.............#~........#.........#...........#............#",
            "#######D###########.#########0##########.###########0#######",
            "#....................+.....m...+.....!.............&.......#",
            "#..................L.........1............G.......~........#",
            "#...L....................+.................L...............#",
            "######.###########0#######.#####o###########################",
            "#=.=.=.=.=.L#=.=.=.=.=.L#...#@...+++.+++...+++.+++......@..#",
            "#...........#...........#..L#..............................#",
            "#...........#...........#...#..L.............G.............#",
            "#~..........#....%......#...#..............................#",
            "#...........#...........#.V.#....+++.+++...+++.+++....v....E",
            "#=.=.=...%..#...........#...#..............................#",
            "#...........#=.=...=.=..#...#.C.........L.........?...L....#",
            "#...........#...........#..................................#",
            "#L....!....=#...~....2..#...#@....~.............$$.........#",
            "#...........#...........#...#..............................#",
            "############################################################",
        },
        Intro = new[]
        {
            "……아.",
            "머리가 깨질 듯이 아팠다.",
            "여기가 어딘지도, 왜 여기에 있는지도 떠오르지 않는다.",
            "윽…!",
            "팔에서 찢어지는 듯한 통증. 손으로 더듬어 보니 끈적한 감촉이 느껴진다.",
            "피다.",
            "……일단… 치료부터 해야 돼…",
        },
        // 선택 0-1
        IntroChoice = () => ChoiceScript("이름 대답", "…누군가 내 이름을 부른 것 같다.",
            new StoryChoice.Option { label = "대답한다", lines = L("…응."), heart = 1, setFlag = "대답" },
            new StoryChoice.Option { label = "대답하지 않는다", lines = L("(…침묵.)") }),
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'p': Inspect("그림", pos, Furniture, "그림", false, "언덕 위에 큰 나무 한 그루가 서 있는 그림.", "…이거…", "여러 번 본 것 같은 기분이 든다.", "이유는 모르겠지만, 가슴이 먹먹해진다.",
                    "(어린 목소리) \"다 그렸다! 봐봐, 우리 나무.\"", "\"나무가 왜 이렇게 기울었어.\"", "\"바람 부는 거야! 몰라?\""); return true;
                case 'f': Inspect("소파", pos, Furniture, "소파", true, "낡고 축 처진 소파. 한쪽만 유독 푹 꺼져 있다.",
                    "(밤늦게 들어오면, 동생은 꼭 여기서 잠들어 있었다.)", "\"…기다린 거야… 늦게 오니까…\"", "…언제 적 기억이지? 그렇게 오래된 일 같지 않은데."); return true;
                case 'd': Inspect("강아지 인형", pos, new Color(0.85f, 0.7f, 0.5f), "강아지 인형", false,
                    "바닥에 떨어진 낡은 강아지 인형.", "한쪽 귀가 떨어져 나갈 듯 너덜너덜하다. 누가 꿰맨 자국이 몇 군데나 있다.",
                    "(배를 누르자, 안에서 아주 작게 '삑' 소리가 났다.)", "…이 소리, 알아.",
                    "(잠들기 전, 누가 늘 이걸 꼭 끌어안고 있었던 것 같다.)", "…꿰맨 건… 나였나."); return true;
                case 'c': Inspect("여자아이 옷", pos, new Color(1f, 0.75f, 0.8f), "여자아이 옷", false,
                    "의자 등받이에 걸린 작은 원피스.", "노란 바탕에 하얀 꽃무늬. 어린 여자아이 옷이다.",
                    "(가슴께에 지워지지 않은 얼룩. 떡볶이 국물 같다.)", "…이걸 왜 아직 안 버렸지.",
                    "(손에 쥐자, 이상하게 놓고 싶지 않았다.)"); return true;
                case 'w': Inspect("멈춘 시계", pos, Furniture, "책상", true, "벽시계. 초침이 움직이지 않는다.", "바늘은 3시 42분에 멈춰 있다.", "…이상하게, 그 숫자가 눈에서 떨어지지 않는다."); return true;
                case 'y': Inspect("달력", pos, Furniture, "책상", false, "벽에 걸린 달력. 몇 월인지 적힌 윗부분이 찢겨 나갔다.",
                    "(23일에 크레용으로 그린 케이크. 삐뚤빼뚤한 글씨: 「내 생일!! 선물 까먹지 마!!」)",
                    "(다른 날엔 빨간 동그라미: 「상가! 약속!!」)", "…누구 생일이지."); return true;
                case 't':   // 선택 1-3
                    ChoiceAt("책상 위 사진", pos, Furniture, "책상", true,
                        L("액자 속 사진. 남자와 여자가 나란히 웃고 있다.", "…누구지…",
                          "(흐릿한 목소리) \"자, 웃어. 하나, 둘—\"",
                          "(장례식장. 검은 옷. 내 옷자락을 꽉 쥐고 우는 작은 손.)",
                          "\"…이제 우리 둘뿐이야?\"", "\"…응.\"", "\"그럼 (닉네임)이 나 버리면 안 돼.\"",
                          "(액자를 들어 뒤집어 보니, 뒷면에 글씨.)", "「우리 막내 첫 돌. 5월.」"),
                        "사진을…",
                        new StoryChoice.Option { label = "엎어 둔다", lines = L("…보면 아파."), guilt = 1 },
                        new StoryChoice.Option { label = "가져간다", lines = L("(사진을 주머니에 넣었다.)"), heart = 1, giveItem = "가족사진" },
                        new StoryChoice.Option { label = "그대로 둔다" })
                        .linesAfterUsed = L("액자 뒷면: 「우리 막내 첫 돌. 5월.」");
                    return true;
                case 'g':   // 선택 1-2
                    ChoiceAt("안경", pos, ItemColor, "안경", false,
                        L("책상 위의 두꺼운 안경. 알이 아주 두껍다."), "…써 볼까?",
                        new StoryChoice.Option
                        {
                            label = "써 본다", memory = 1, effect = LetterEffect.Headache,
                            lines = L("…안 보이니까…", "……윽…!", "어지럽다. 시력이 심하게 안 좋은 사람의 것 같다.",
                                      "(\"야, 내 안경 어딨어? 하나도 안 보여!\")", "(동생은 안경 없으면 한 발짝도 못 걸었다.)",
                                      "(그래서 늘 내가 손을 잡고 앞에 갔다. 길을 알려 주면서.)"),
                        },
                        new StoryChoice.Option { label = "그냥 둔다", lines = L("…남의 거야.") })
                        .linesAfterUsed = L("아주 두꺼운 안경. 다시 쓰고 싶지는 않다.");
                    return true;
                case 'x':   // 선택 1-1
                {
                    var body = ChoiceAt("시체", pos, new Color(0.4f, 0.1f, 0.1f), "시체", false,
                        L("엎드린 채 움직이지 않는다. 얼굴은 반대편을 보고 있다."), "…얼굴을 확인할까?",
                        new StoryChoice.Option
                        {
                            label = "확인한다", memory = 1, guilt = 1, setFlag = "시체확인", effect = LetterEffect.Headache,
                            lines = L("(손을 뻗는다. 손이 떨린다.)", "(어깨를 잡고 돌리려는 순간—)", "(머리가 깨질 듯 아프다.)", "…못 하겠어."),
                        },
                        new StoryChoice.Option { label = "보지 않는다", lines = L("…지금은 안 돼.", "(시선을 돌렸다.)") });
                    body.linesAfterUsed = L("…보지 말자.");
                    var st = body.gameObject.AddComponent<StoryTrigger>();
                    st.lines = new[] { "쿵.", "…뭐야… 이거…", "단단한 물건 같기도 하고, 아닌 것 같기도 한 이상한 감촉.", "하지만 지금은 확인할 수 없다.", "일단… 불부터…" };
                    return true;
                }
                case 's':
                {
                    var sw = MakeSwitch(pos);
                    var reveal = Script("불 켜진 뒤 대사",
                        "…아…", "내가 밟았던 것이 무엇인지, 알게 됐다.", "그건, 사람이었다.", "이미 죽어버린, 시체.", "………",
                        "여기가 어디인지, 왜 내가 여기 있는지, 나는 누구인지—", "아무것도 기억나지 않는다.", "…상처부터…");
                    On(sw.onInteract, reveal.Play);
                    return true;
                }
                case 'k':
                {
                    var l = MakeLetter("떨어진 책", pos, "떨어진 책", "편지",
                        "(닉네임)에게.\n\n이걸 보고 있다면…\n넌 아마 많이 아프고, 많이 헷갈릴 거야.\n괜찮아. 천천히 해.\n\n나머지 편지를 찾아줘.\n병원 안에 있어.\n\n팔찌, 빼지 마.");
                    l.giveItem = "팔찌";
                    l.linesBeforeReading = new[] { "…!", "이건… 내가 찾던…", "(책을 집어 들자, 툭— 무언가가 떨어진다.)", "편지. 그리고— 팔찌.", "(손에 쥐는 순간, 이상하게 익숙한 감각이 느껴진다.)" };
                    l.linesAfterReading = new[] { "…편지…?", "…편지를 찾으면…", "…기억이 돌아올까…" };
                    // 선택 1-4
                    var band = ChoiceScript("팔찌", "팔찌를…",
                        new StoryChoice.Option { label = "손목에 찬다", lines = L("(팔찌를 손목에 감았다.)", "떨리던 손이 조금 진정됐다."), heart = 1, setFlag = "팔찌참" },
                        new StoryChoice.Option { label = "주머니에 넣는다", lines = L("…내 건지도 모르는데."), setFlag = "팔찌주머니" });
                    band.linesBefore = L("(문방구 앞. 구슬을 고르는 작은 손.)", "\"하나는 네 거. 똑같은 거야.\"", "\"잃어버려도 찾을 수 있게.\"");
                    On(l.onRead, band.Play);
                    return true;
                }
                case 'D':
                {
                    // 안에서 잠긴 문. 비밀번호 = 동생 생일 0523 (사진 뒷면 "5월" + 달력 "23일")
                    var door = Obj("잠긴 문", pos, Furniture, "문", 0, objects);
                    door.layer = wallLayer;
                    door.AddComponent<BoxCollider2D>();
                    Trigger(door, 1.8f);
                    var lk = door.AddComponent<PasswordLock>();
                    lk.password = "0523";
                    lk.linesBefore = L("(문을 다시 본다. 손잡이 위에 번호 자물쇠가 달려 있다. 네 자리.)", "…안에서 잠가 둔 거야.",
                        "…우리 집 비밀번호는 늘… 동생 생일이었는데.", "…동생 생일이… 언제였지.");
                    lk.linesAgain = L("(번호 자물쇠. 네 자리.)");
                    lk.linesWrong = L("(삐빅— 열리지 않는다.)");
                    lk.hintLines = L("…생일. 이 방 어딘가에 적혀 있었던 것 같은데.", "(달력… 사진…)");
                    lk.linesRight = L("(삐리릭— 철컥.)", "…맞아. 5월 23일.", "(문이 열린다.)");
                    var fb = AddFlashback(door, "회상1",
                        "아…", "나는 이 방에 있었다.", "책장 위에 있는 무언가를 꺼내려다가—", "악…!",
                        "발을 헛디뎌 넘어졌다. 그리고 그대로— 문 손잡이에 머리를 부딪쳤다.", "쿵!",
                        "책이 쏟아지고, 무의식적으로 손으로 막으려다가— 팔을 베였다.", "……하… 하…",
                        "…기억났다…", "완전히는 아니지만, 적어도— 여기에 온 이유는.",
                        "…편지…", "책상. 그 위에… 뭐가 있었는데…");
                    lk.firstFlashback = fb;
                    On(fb.onFinished, lk.Ask);
                    Hide(lk.onUnlocked, door);
                    Talk("복도 첫 대사", pos + Vector2.right, 1f,
                        "……하…", "피가 생각보다 많이 흐른다.", "…폐병원인가…",
                        "이상할 정도로 조용하다. 사람의 흔적은 있는데, 사람은 없다.", "지혈해야 돼…", "…뭔가… 찾아야…");
                    return true;
                }
                case 'B':   // 선택 2-1
                {
                    var b = ChoiceAt("붕대", pos, Color.white, "붕대", false,
                        L("붕대와 소독약이다.", "(소독약을 붓는 순간 눈앞이 번쩍했다.)", "……읏…!",
                          "(…손이 기억하고 있었다. 붕대를 감는 순서.)",
                          "(\"가만있어 봐. 아파도 참아.\" 무릎이 다 까진 어린 동생.)", "(\"…(닉네임)이 의사 하면 되겠다.\")"),
                        "붕대를…",
                        new StoryChoice.Option { label = "전부 감는다", lines = L("(팔을 단단히 감쌌다. 피가 멈췄다.)") },
                        new StoryChoice.Option { label = "반만 감고 남긴다", lines = L("(팔을 감쌌다. 피가 멈췄다.)", "…나중에 또 필요할지도."), giveItem = "남은 붕대" });
                    On(b.onFinished, player.GetComponent<Bleeding>().Stop);
                    Hide(b.onFinished, b.gameObject);
                    return true;
                }
                case 'm':   // 선택 2-2
                {
                    var man = ChoiceTouch("남자 첫 등장", pos, 3f, "(복도 끝, 모자를 깊게 눌러쓴 남자가 서 있다.)",
                        new StoryChoice.Option { label = "쫓아간다", lines = L("(달려갔지만, 남자는 사라졌다.)", "…저기, 뭔가 놓여 있어."), memory = 1 },
                        new StoryChoice.Option { label = "부른다", lines = L("…저기요!", "(남자가 아주 잠깐 멈칫했다. 그리고 사라졌다.)"), heart = 1, setFlag = "남자부름" },
                        new StoryChoice.Option { label = "무시하고 다른 길로", lines = L("(…다시 보니 아무도 없다.)") });
                    man.linesBefore = L("…!", "(경비원이 아니다. 남자는 말없이 손을 들어 한쪽을 가리킨다.)");
                    named["남자 선택"] = man.gameObject;
                    return true;
                }
                case 'h':
                {
                    var l = MakeLetter("숨은 편지", pos, "편지", "숨은 편지",
                        "(닉네임).\n\n따라와 줘서 고마워.\n…위험하게 뛰지는 말고.\n\n넌 어릴 때부터\n나 잡으러 오면 꼭 넘어졌잖아.");
                    l.linesAfterReading = new[] { "…나를 아는 사람이야." };
                    l.gameObject.SetActive(false);
                    named["숨은 편지"] = l.gameObject;
                    return true;
                }
                case 'o':   // 선택 2-3
                    ChoiceAt("307호", pos, Furniture, "문", true,
                        L("다른 병실 문과 똑같은데, 이 문만 손잡이가 깨끗하다.", "(이름표는 긁혀서 지워져 있다. 「307」)", "(안에서 아주 희미하게… 삐— 삐— 기계 소리.)"),
                        "…",
                        new StoryChoice.Option { label = "\"누구 있어요?\"", lines = L("(대답은 없다.)"), memory = 1 },
                        new StoryChoice.Option { label = "\"…기다려.\"", lines = L("…왜 그런 말을 했지, 나."), heart = 1, setFlag = "기다려" },
                        new StoryChoice.Option { label = "지나간다" })
                        .linesAfterUsed = L("잠겨 있다. 아무 소리도 나지 않는다.");
                    return true;
                case 'i':   // 선택 2-4
                    ChoiceAt("TV", pos, new Color(0.2f, 0.2f, 0.25f), "책상", true,
                        L("대기실 TV. 화면에 지직거리는 노이즈.", "「…오늘 오후… 3시 40분경… 시내 상가 앞 횡단…」"), "…",
                        new StoryChoice.Option { label = "끝까지 본다", lines = L("「…트럭이… 보행자를… 두 명이… 의식불…」", "(치직— 화면이 꺼졌다.)", "……", "(이유 없이 손끝이 차가워졌다.)"), memory = 1, guilt = 1 },
                        new StoryChoice.Option { label = "끈다", lines = L("(치직— 화면을 껐다.)") })
                        .linesAfterUsed = L("꺼져 있다. 화면에 내 얼굴이 비친다.");
                    return true;
                case 'v':   // 선택 2-8
                {
                    var voice = ChoiceTouch("목소리", pos, 1.2f, "꼭… 찾아줘…",
                        new StoryChoice.Option { label = "\"…찾을게.\"", heart = 1 },
                        new StoryChoice.Option { label = "\"누구야?\"", lines = L("(대답은 없었다. 팔찌가 조금 따뜻해진 것 같았다.)"), memory = 1 });
                    voice.linesBefore = L("편지를… 전부 모으면…", "…뭔가 알 수 있을 것 같아.", "(어딘가에서, 누군가의 목소리가 들린 것 같았다.)");
                    return true;
                }
                case 'a':
                {
                    var l = MakeLetter("편지 2", pos, "편지", "편지 2", "밥은 먹었어? …여긴 밥이 없구나.\n\n그럼 그냥 기억이라도 해.\n네가 끓여 준 라면. 계란 터뜨려서, 파 잔뜩.\n\n힘내. 조금만 더.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.HealOne;
                    l.linesBeforeReading = new[] { "편지가 떨어져 있다." };
                    l.linesAfterReading = new[] { "…라면.", "(조금 힘이 났다.)" };
                    return true;
                }
                case 'b':
                {
                    var l = MakeLetter("편지 3", pos, "편지", "편지 3", "미안해.\n\n그날 내가 나가지만 않았으면.\n그날 내가 커피 사 온다고만 안 했으면.\n\n…아니야. 지금은 이 얘기 하지 말자.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.Headache;
                    l.linesBeforeReading = new[] { "또 편지다." };
                    l.linesAfterReading = new[] { "윽… 머리가…", "…그날…? 무슨 날…?" };
                    return true;
                }
            }
            return false;
        },
        After = () => Show(named["남자 선택"].GetComponent<StoryChoice>().options[0].onChosen, named["숨은 편지"]),
    };

    static Spec Stage2() => new Spec
    {
        Name = "02_Stage2_Annex", Music = "바깥", Next = "03_Stage3_Mall",
        Dark = 0.5f,
        Map = new[]
        {
            "################################",
            "#.....w........#.h.....g..#....#",
            "#..T...........#..a...L...#..c.#",
            "#..............D..........R....#",
            "#.P....C.......#....G.....#....#",
            "#..............#..k....b..#....#",
            "#......1.......#..........#....#",
            "################################",
        },
        Intro = new[] { "…바깥 공기다.", "…동생.", "(처음으로 그 단어가 입 밖으로 나왔다. 가슴 한가운데가 쿡 하고 아팠다.)", "편지를… 더 찾아야 해.", "저 건물… 별관인가." },
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'w':   // 선택 3-1
                    ChoiceAt("그네", pos, Furniture, "책상", false, L("녹슨 그네. 바람도 없는데 혼자 흔들린다."), "…",
                        new StoryChoice.Option
                        {
                            label = "밀어 본다", memory = 1, heart = 1,
                            lines = L("(\"더 세게! 하늘까지!\")", "(\"떨어진다, 꽉 잡아.\")", "(\"안 떨어져! (닉네임)이 밀어 주잖아!\")", "…그 말을, 평생 믿게 해 주고 싶었다."),
                        },
                        new StoryChoice.Option { label = "지나간다" })
                        .linesAfterUsed = L("끼익… 끼익…");
                    return true;
                case 'h':   // 선택 3-2
                    ChoiceAt("이층 침대", pos, Furniture, "침대", true, L("이층 침대. 아래 칸은 반듯, 위 칸 이불은 엉망.", "…위가 동생 자리였지."), "…",
                        new StoryChoice.Option
                        {
                            label = "아래 칸에 누워 본다", memory = 1,
                            lines = L("(\"(닉네임), 자?\" \"자.\" \"자는 사람이 대답을 해?\")", "(\"나중에 커서도 같이 살자. 옆집 살면 되잖아.\")", "(\"…그래. 옆집.\" \"약속이다?\")"),
                        },
                        new StoryChoice.Option { label = "위 칸 이불을 개어 준다", lines = L("…맨날 안 개더라."), heart = 1 },
                        new StoryChoice.Option { label = "그냥 둔다" })
                        .linesAfterUsed = L("이층 침대.");
                    return true;
                case 'g':   // 선택 3-3
                    ChoiceAt("책상 서랍", pos, Furniture, "책상", true, L("서랍에 「내 거! 열지 마!」 스티커.", "(열어 보니 성적표 한 장. 수학 32점.)"), "…",
                        new StoryChoice.Option { label = "못 본 걸로 하고 닫는다", heart = 1, setFlag = "성적표덮음" },
                        new StoryChoice.Option { label = "가져간다", lines = L("(성적표를 챙겼다.)"), giveItem = "32점 성적표" })
                        .linesAfterUsed = L("…못 본 걸로 하자.");
                    return true;
                case 'k':   // 선택 3-4
                    ChoiceAt("냉장고", pos, Color.white, "책상", true,
                        L("냉장고 문에 메모가 빽빽하다. 전부 같은 글씨.", "「오늘 늦게 와? 밥 해 놨어」「약 먹어! 두통약 식탁 위」", "「토요일 상가 가기!! 까먹지 마」", "…아주 최근 메모들이다. 20년 전이 아니라."), "…",
                        new StoryChoice.Option { label = "메모를 뗀다", lines = L("(「약 먹어!」 메모를 주머니에 넣었다.)"), giveItem = "두통약 메모", memory = 1 },
                        new StoryChoice.Option { label = "둔다" })
                        .linesAfterUsed = L("「토요일 상가 가기!! 까먹지 마」");
                    return true;
                case 'R':   // 선택 3-5
                {
                    var door = ChoiceAt("창고 문", pos, Furniture, "문", true,
                        L("「창고」 잠겨 있다.", "(옆 방 환기구가 보인다. 바닥엔 빈 병. 근처엔 경비원.)"), "어떻게 들어갈까?",
                        new StoryChoice.Option { label = "환기구로 기어간다", lines = L("(좁은 환기구를 기어간다. 먼지가 코로 들어온다.)", "…콜록… 어릴 때 숨바꼭질하면 꼭 이런 데 숨었는데…") },
                        new StoryChoice.Option { label = "빈 병을 던져 유인한다", lines = L("(쨍그랑—)", "(발소리가 멀어진다.)", "…어릴 때 동생이 이렇게 날 따돌렸었지."), memory = 1 });
                    door.gameObject.layer = wallLayer;
                    Hide(door.onFinished, door.gameObject);
                    return true;
                }
                case 'a':
                {
                    var l = MakeLetter("편지 4", pos, "편지", "편지 4", "기억나? 이 방.\n넌 맨날 아래 칸, 나는 위 칸.\n나 무서운 꿈 꾸면 넌 위 칸으로 올라와 줬어.\n\n지금은 네가 무서운 꿈 속에 있는 거야.\n이번엔 내가 올라갈게.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.HealOne;
                    l.linesAfterReading = new[] { "…동생…", "20년 전… 동생이 사라졌다.", "그건 기억난다." };
                    l.flashback = AddFlashback(l.gameObject, "회상2", "(동생이 사라진 날.)", "아무리 불러도… 대답이 없었다.");
                    return true;
                }
                case 'b':
                {
                    var l = MakeLetter("편지 5", pos, "편지", "편지 5", "(닉네임).\n20년 전에 내가 사라졌다고 생각하지?\n\n…아니야.\n그건 네가 만든 이야기야.\n\n괜찮아. 끝에 가면 알게 될 거야.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.Headache;
                    l.linesBeforeReading = new[] { "(창고 바닥에 검은 배낭. 무언가를 꺼내 간 자국만 남아 있다.)" };
                    l.linesAfterReading = new[] { "…무슨 소리야… 내가 만든 이야기라니…" };
                    l.flashback = AddFlashback(l.gameObject, "회상3",
                        "(20년 전. 동생이 사라졌다.)", "(찾고, 또 찾았다.)", "(동생 방 옷장에서 이 배낭을 발견했다. 손전등, 지도, 열쇠.)",
                        "\"…여기 간 거야. 너, 여기 간 거지.\"", "(그 장비를 들고— 이 건물에 들어왔다. 그리고 쓰러졌다.)");
                    // 선택 3-6
                    var think = ChoiceScript("회상 뒤", "…20년 전이라면, 소파의 동생은? 냉장고 메모는?",
                        new StoryChoice.Option { label = "더 생각한다", lines = L("(머리가 깨질 듯 아프다.)", "…뭔가… 틀렸어."), memory = 2, effect = LetterEffect.Headache, setFlag = "의심" },
                        new StoryChoice.Option { label = "생각하지 않기로 한다", lines = L("…그래서 여기 있었구나.", "(그렇게 믿기로 했다.)"), guilt = 1 });
                    On(l.flashback.onFinished, think.Play);
                    return true;
                }
                case 'c':
                {
                    var l = MakeLetter("편지 6", pos, "편지", "편지 6", "기억나? 우리 그 나무 밑에 묻었던 거.\n어른 되면 같이 열자고 했던 거.\n\n…같이 못 열 것 같아서 미안해.\n그러니까 네가 먼저 열어.\n\n무서우면 숨어.\n넌 어릴 때부터 숨바꼭질 잘했잖아.");
                    l.giveItem = "나무의 기억";
                    l.linesAfterReading = new[] { "…나무.", "어릴 때 동생이랑 타임캡슐을 묻었던… 그 나무." };
                    return true;
                }
                case 'T':
                {
                    var tree = Inspect("나무", pos, new Color(0.2f, 0.5f, 0.25f), "나무", true,
                        "…여기다.", "(나무 밑동에 칼로 새긴 두 이름. 사이에 동그라미 두 개.)", "(맨손으로 흙을 판다. 녹슨 과자 깡통이 나온다.)", "「열지 마시오!! 어른 되면 같이 열기!!」");
                    tree.requiredItem = "나무의 기억";
                    tree.linesWithoutItem = new[] { "커다란 나무다.", "…왠지 낯익다." };
                    tree.onlyOnce = true;
                    tree.giveItem = "별 구슬";
                    // 선택 3-7
                    var open = ChoiceScript("타임캡슐", "…같이 열자고 했는데.",
                        new StoryChoice.Option { label = "\"미안. 먼저 열게.\"", heart = 1 },
                        new StoryChoice.Option { label = "말없이 연다" },
                        new StoryChoice.Option { label = "열지 않고 돌아선다", lines = L("(언덕 아래, 그 남자가 고개를 젓는다.)", "…열라는 거지."), memory = 1, askAgain = true });
                    On(tree.onInteract, open.Play);
                    var fb = AddFlashback(tree.gameObject, "회상4",
                        "(크레용 그림. 쪽지 두 장. 흙투성이 두 아이 사진. 그리고 하얀 별 구슬 하나.)",
                        "(\"(닉네임)! 더 깊이 파야 돼!\")", "(\"이거 언제 열어?\" \"어른 되면! 그때 같이 열자!\")",
                        "(동생이 자기 팔찌에서 구슬 하나를 빼서 넣었다. \"표시야. 우리 둘이 여기 묻었다는.\")",
                        "(\"약속!\" 흙 묻은 작은 새끼손가락.)", "……같이… 열자고 했잖아…");
                    On(open.onFinished, fb.Play);
                    // 선택 3-8
                    var man = ChoiceScript("나무 뒤 남자", "(나무 너머, 그 남자가 서 있다. 이번엔 사라지지 않는다.)",
                        new StoryChoice.Option { label = "다가간다", lines = L("(두 걸음 앞에서 사라졌다. 바닥에 하얀 손수건.)"), giveItem = "손수건" },
                        new StoryChoice.Option { label = "\"…고마워.\"", lines = L("(남자가 아주 작게 고개를 끄덕이고 사라졌다.)"), heart = 1 },
                        new StoryChoice.Option { label = "그냥 간다" });
                    man.linesBefore = L("(남자가 언덕 아래를 가리킨다. 멀리, 낡은 상가 간판.)");
                    On(fb.onFinished, man.Play);
                    On(man.onFinished, Exit(cur.Next).Go);
                    return true;
                }
            }
            return false;
        },
    };

    static Spec Stage3() => new Spec
    {
        Name = "03_Stage3_Mall", Music = "상가", Next = "04_Stage4_ThatDay",
        Dark = 0.05f, PlayerLight = 3f,
        Map = new[]
        {
            "####################################",
            "#P....#...m.....#...n....#....k....#",
            "#.....D...a.....#...L....#....c....#",
            "#..C..#.........D........D.........#",
            "#.....#....X....#....Y...#...X...h.#",
            "#..b..#..L......#....f...#..L..1...#",
            "#.....#.....r...#........#....C....#",
            "####################################",
        },
        Intro = new[] { "…여긴 어디지.", "상가…?", "(셔터가 드르륵— 쾅. 저절로 닫혔다.)", "(어둠 속에서 무언가 움직인다. 사람의 모양을 흉내 낸 무언가.)", "숨어야 해…", "(괴물은 소리에 민감하다. 뛰지 말자.)" },
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'm':   // 선택 4-1
                    ChoiceAt("거울", pos, new Color(0.7f, 0.8f, 0.9f), "책상", true,
                        L("금이 간 전신 거울. 흙과 피로 엉망인 내 얼굴.", "…이게 나구나.", "(…거울 속 내 뒤에, 누군가 서 있는 것 같다.)"), "…",
                        new StoryChoice.Option { label = "뒤돌아본다", lines = L("(아무도 없다.)", "(바닥에 하늘색 실 한 가닥.)"), memory = 1 },
                        new StoryChoice.Option { label = "계속 거울을 본다", lines = L("(거울 속 그림자가 아주 천천히 손을 들어, 내 어깨 위에 얹는다.)", "…따뜻하다."), heart = 1 })
                        .linesAfterUsed = L("내 얼굴. 그리고 아무도 없는 뒤.");
                    return true;
                case 'r':   // 선택 4-2
                    ChoiceAt("장난감 진열장", pos, Furniture, "진열대", true,
                        L("부서진 로봇 장난감.", "(\"산타 진짜 있어!!\" …두 달 용돈을 모아 몰래 사 줬었다.)"), "…",
                        new StoryChoice.Option { label = "고쳐 본다", lines = L("(팔 하나를 끼웠다.)", "…다 고칠 순 없네."), giveItem = "로봇 팔" },
                        new StoryChoice.Option { label = "둔다" })
                        .linesAfterUsed = L("부서진 로봇.");
                    return true;
                case 'n':   // 선택 4-4
                    ChoiceAt("벤치", pos, Furniture, "소파", false,
                        L("에스컬레이터 옆 낡은 벤치. 빈 종이컵 하나.", "(\"여기 앉아 있어. 금방 올게.\")", "…누가 한 말이지?"), "…",
                        new StoryChoice.Option { label = "앉는다", lines = L("(하늘색 니트가 손을 흔들며 멀어지는 뒷모습.)", "…왜 나는… 앉아 있었지."), memory = 1, guilt = 1 },
                        new StoryChoice.Option { label = "앉지 않는다", lines = L("…앉으면 안 될 것 같아."), heart = 1 })
                        .linesAfterUsed = L("빈 종이컵.");
                    return true;
                case 'h':   // 선택 4-6
                {
                    var man = ChoiceTouch("에스컬레이터 남자", pos, 3f, "(에스컬레이터 위, 그 남자.)",
                        new StoryChoice.Option { label = "\"너\"라고 부른다", lines = L("…잠깐만…! 너—", "(왜 '당신'이 아니라 '너'라고 했는지, 나도 몰랐다.)", "(남자는 사라졌다.)"), memory = 1 },
                        new StoryChoice.Option { label = "아무 말도 하지 않는다", lines = L("(남자는 사라졌다.)") });
                    man.linesBefore = L("(남자가 말없이 복도 끝, 불이 하나만 켜진 커피 가게를 가리킨다.)");
                    return true;
                }
                case 'k':   // 선택 4-7
                    ChoiceAt("커피 두 잔", pos, new Color(0.55f, 0.35f, 0.2f), "식탁", true,
                        L("커피 가게. 테이블 위에 커피 두 잔. 아직 김이 오른다.", "(아메리카노 하나, 바닐라라떼 하나.)", "(영수증: 오후 3:38)"), "…",
                        new StoryChoice.Option { label = "바닐라라떼를 마신다", lines = L("…달아.", "(몸에 힘이 돈다.)"), heart = 1, effect = LetterEffect.HealAll },
                        new StoryChoice.Option { label = "아메리카노를 마신다", lines = L("…써. 넌 이걸 맨날…"), memory = 1 },
                        new StoryChoice.Option { label = "마시지 않는다", lines = L("…두 잔 다, 주인이 있어.") })
                        .linesAfterUsed = L("아직 따뜻하다.");
                    return true;
                case 'f':
                {
                    var it = Inspect("손전등", pos, ItemColor, "손전등", false, "(카운터 밑에 검은 배낭. 별관 창고의 그 배낭이다.)", "(묵직한 손전등. 손잡이에 글씨: 「(닉네임) 거. 어두운 데 무서워하니까.」)", "…동생 거야.", "(F 키: 켜기/끄기. 빛을 비추면 괴물이 멈칫하고, 계속 비추면 사라진다.)");
                    it.giveItem = "손전등";
                    it.sound = "아이템";
                    Hide(it.onInteract, it.gameObject);
                    return true;
                }
                case 'a':
                {
                    var l = MakeLetter("쪽지 1", pos, "쪽지", "쪽지 1", "커피.\n\n(뒷면에 작게) 넌 단 거. 난 쓴 거.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.SpeedUp;
                    l.linesAfterReading = new[] { "…커피?", "(몸이 가벼워졌다.)" };
                    return true;
                }
                case 'b':
                {
                    var l = MakeLetter("쪽지 2", pos, "쪽지", "쪽지 2", "몇 시였지?\n\n3:40? 3:41? … 3:42.\n3:42.\n3:42.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.Headache;
                    l.linesAfterReading = new[] { "윽…", "…3시 42분… 그 시계…" };
                    return true;
                }
                case 'c':
                {
                    var l = MakeLetter("쪽지 3", pos, "쪽지", "마지막 쪽지", "이번엔 늦지 마.\n\n…아니, 그날 너는 늦지 않았어.\n늦은 건 나야.\n그러니까 이번엔—");
                    l.linesAfterReading = new[] { "(멀리서 경적 소리.)", "빠아아아앙—" };
                    var fb = AddFlashback(l.gameObject, "", "…!", "(눈앞이 하얗게 변한다.)");
                    fb.pictureName = "";
                    l.flashback = fb;
                    On(fb.onFinished, Exit(cur.Next).Go);
                    return true;
                }
            }
            return false;
        },
    };

    static Spec Stage4() => new Spec
    {
        Name = "04_Stage4_ThatDay", Music = "그날", Next = "05_Stage5_Choice",
        Dark = 1f, Headache = true,
        Map = new[]
        {
            "##############################################",
            "#........#...................#...............#",
            "#.H..S...#...q.......w.......#...............#",
            "#.P....b.D......n............D.......Z.......#",
            "#..T.....#...........m.......#...............#",
            "#........#..........C........#...............#",
            "##############################################",
        },
        Intro = new[] { "……", "동생: (닉네임). 일어나. 벌써 열 시야.", "(햇빛. 따뜻한 이불. 익숙한 천장.)", "(침대 옆에 동생이 서 있다. 두꺼운 안경. 하늘색 니트.)", "동생: 괜찮아? 식은땀 엄청 흘리던데. 악몽 꿨어?" },
        // 선택 5-1
        IntroChoice = () => ChoiceScript("눈 떴을 때", "…",
            new StoryChoice.Option { label = "끌어안는다", lines = L("동생: 어?! 왜 이래, 징그럽게!", "(…그래도 등을 토닥여 준다.)"), heart = 1 },
            new StoryChoice.Option { label = "이름을 부른다", lines = L("동생: 응. 왜. 나 여기 있잖아."), memory = 1 },
            new StoryChoice.Option { label = "아무 말도 못 한다", lines = L("동생: …진짜 악몽 꿨구나.") }),
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'H': Inspect("침대", pos, Furniture, "침대", true, "내 침대다. 머리맡에 빈 두통약 껍데기 여러 개.", "…이렇게 많이 먹었었나."); return true;
                case 'T':   // 선택 5-2, 5-3
                {
                    var meal = ChoiceAt("식탁", pos, Furniture, "식탁", true,
                        L("(밥과 미역국, 군데군데 탄 계란말이.)", "동생: 내가 했어. 맛없어도 먹어. 오늘 특별한 날이니까.", "동생: 까먹었지? 오늘 상가 가기로 했잖아. 토요일!", "(미역국을 한 숟가락 떴다. …엄청 짜다.)"), "…",
                        new StoryChoice.Option { label = "\"짜.\"", lines = L("동생: 아 진짜? 소금 두 번 넣었나 봐.") },
                        new StoryChoice.Option { label = "\"맛있어.\"", lines = L("동생: 거짓말. 얼굴에 짜다고 써 있어.", "(동생이 웃었다. 목 안쪽이 꽉 막혔다.)") },
                        new StoryChoice.Option { label = "말없이 다 먹는다", lines = L("동생: …오늘 진짜 이상하다, 너."), heart = 1 });
                    meal.linesAfterUsed = L("(잘 먹었다.)");
                    var pill = ChoiceScript("두통약", "식탁 위에 두통약이 있다.",
                        new StoryChoice.Option { label = "먹는다", lines = L("(약을 삼켰다.)", "동생: 잘했어. 이제 가자!"), setFlag = "두통약" },
                        new StoryChoice.Option { label = "안 먹는다", lines = L("…괜찮아.", "동생: 맨날 괜찮대. 가자!"), setFlag = "두통약안먹음" });
                    pill.linesBefore = L("동생: 약 먹어! 두통약 식탁 위에 있잖아.");
                    On(meal.onFinished, pill.Play);
                    return true;
                }
                case 'b':   // 선택 5-4
                {
                    var bead = ChoiceTouch("현관 팔찌", pos, 1f, "…",
                        new StoryChoice.Option { label = "별 구슬 이야기를 한다", lines = L("…내가 갖고 있어.", "동생: …어? 그게 왜 너한테 있어?", "(잠깐의 정적. 동생이 웃어넘긴다.)"), memory = 1 },
                        new StoryChoice.Option { label = "말하지 않는다", lines = L("동생: 언제 그 나무 열러 가자.", "…응. 가자. 꼭.") });
                    bead.showIf = "별 구슬";
                    bead.linesBefore = L("동생: 손. 안경 김 서려서 앞이 안 보여.", "(동생 손목의 팔찌. 하얀 별 구슬 자리가 비어 있다.)");
                    return true;
                }
                case 'q':   // 선택 5-5
                    ChoiceAt("옷가게", pos, Furniture, "진열대", true,
                        L("(밝은 상가. 사람들, 음악, 커피 냄새. …여기, 거기네.)", "동생: 이거 어때? 이거 나한테 어울려?", "(하늘색 니트.)"), "…",
                        new StoryChoice.Option { label = "사 준다", lines = L("동생: 진짜?! 이거 입고 갈래!"), heart = 1 },
                        new StoryChoice.Option { label = "\"다른 거 봐.\"", lines = L("동생: 에이, 이게 제일 예쁜데.", "(결국 동생은 그 니트를 샀다.)", "…결국 이 니트구나.") })
                        .linesAfterUsed = L("동생: 헤헤.");
                    return true;
                case 'w':   // 선택 5-6
                    ChoiceAt("장난감 가게", pos, Furniture, "진열대", true,
                        L("동생: 저거 나 어릴 때 갖고 놀던 거랑 똑같다. 산타가 준 거."), "…",
                        new StoryChoice.Option { label = "\"산타 아닌 거 알았다며.\"", lines = L("동생: …어떻게 알았어?", "그냥. 알 것 같았어."), memory = 1 },
                        new StoryChoice.Option { label = "\"…그래, 산타.\"", lines = L("동생: 치, 아직도 우기네.") , heart = 1 })
                        .linesAfterUsed = L("반짝이는 로봇 장난감.");
                    return true;
                case 'S':
                {
                    var sib = Obj("동생", pos, new Color(1f, 0.6f, 0.75f), "동생", 5, objects);
                    var rb = sib.AddComponent<Rigidbody2D>();
                    rb.gravityScale = 0;
                    rb.freezeRotation = true;
                    Trigger(sib, 1.6f);
                    sib.AddComponent<FollowTarget>().target = player.transform;
                    var it = sib.AddComponent<Interactable>();
                    it.lines = new[] { "동생: 왜? 아직 머리 아파?", "동생: 무리하지 마." };
                    named["동생"] = sib;
                    return true;
                }
                case 'n':   // 선택 5-7
                {
                    var bye = ChoiceTouch("커피", pos, 1.5f, "(동생이 가방을 멘다.)",
                        new StoryChoice.Option { label = "\"가지 마.\"", lines = L("동생: 왜? 금방 온다니까.", "…그냥. 가지 마.", "동생: …금방 와. 진짜 금방.", "(손끝이 미끄러지듯 빠져나갔다.)"), guilt = 1, memory = 1 },
                        new StoryChoice.Option { label = "\"같이 가자.\"", lines = L("동생: 어지럽다며! 앉아 있어. 넘어지면 어쩌려고."), heart = 1 },
                        new StoryChoice.Option { label = "\"다녀와.\"", lines = L("동생: 금방 와!") });
                    bye.linesBefore = L("(쿡. 머리 안쪽이 찔리듯 아프다.)", "동생: 괜찮아? 얼굴 완전 하얘.", "동생: 여기 있어. 내가 커피 사 올게. 바닐라라떼 맞지?", "…커피?", "동생: 2층 거 말고 길 건너 거. 거기가 맛있어.");
                    named["커피"] = bye.gameObject;
                    return true;
                }
                case 'm':   // 선택 5-8
                {
                    var man = ChoiceAt("남자", pos, new Color(0.1f, 0.1f, 0.1f), "길 안내하는 남자", false,
                        L("(동생이 상가 밖으로 나갔다.)", "(누군가 벤치 옆에 섰다. 모자를 깊게 눌러쓴 남자.)", "남자: …잊은 거 없어?"), "(남자가 쪽지를 내민다.)",
                        new StoryChoice.Option { label = "손목을 붙잡는다", lines = L("(소매가 걷히며 구슬 팔찌가 보였다. 하얀 별 구슬 자리가 비어 있다.)", "…너…", "(남자가 손을 빼고 사라졌다.)"), memory = 2 },
                        new StoryChoice.Option { label = "쪽지만 받는다", lines = L("(남자는 쪽지를 건네고, 사라졌다.)") });
                    ((BoxCollider2D)man.GetComponent<Collider2D>()).size = Vector2.one * 1.8f;
                    var note = new GameObject("그날의 쪽지").AddComponent<Letter>();
                    note.transform.SetParent(objects);
                    note.title = "쪽지";
                    note.body = "잊은 거 없어?\n\n오후 3시 42분.\n상가 앞 횡단보도.\n\n이번엔\n늦지 마.\n\n(뒷면, 아주 작게)\n…미안. 이것밖에 못 해 줘서.";
                    note.giveItem = "그날의 쪽지";
                    note.linesAfterReading = new[] { "…3시 42분… 횡단보도…", "커피. 횡단보도. 몇 시였지.", "…동생이 아직 안 왔다.", "…아.", "(오늘이다. 그날이다.)" };
                    On(note.onRead, timer.StartTimer);
                    On(man.onFinished, note.Play);
                    Hide(man.onFinished, man.gameObject);
                    man.gameObject.SetActive(false);
                    named["남자"] = man.gameObject;
                    return true;
                }
                case 'D':   // 선택 5-9
                {
                    if (pos.x < 20) return false;   // 집 문은 그냥 열림
                    var door = LockedDoor(pos, "그날의 쪽지", new[] { "(…아직 나갈 때가 아니다.)" }, "(뛴다.)");
                    var path = ChoiceScript("내려가는 길", "어느 길로?",
                        new StoryChoice.Option { label = "에스컬레이터", lines = L("(사람이 너무 많다.)", "죄송합니다! 비켜 주세요!") },
                        new StoryChoice.Option { label = "비상계단", lines = L("(아무도 없는 계단. 어두운 상가가 겹쳐 보인다.)", "…여긴 알아. 한 번 와 봤어.") });
                    UnityEventTools.AddFloatPersistentListener(path.options[0].onChosen, timer.AddMinutes, 1f);
                    On(door.onInteract, path.Play);
                    return true;
                }
                case 'Z':
                {
                    var st = Talk("사고 현장", pos, 1.5f, "…!", "(커피 두 잔을 든 하늘색 니트가 길을 건너고 있다.)", "동생: (닉네임)! 왜 나왔어!", "(신호를 무시하고 달려오는 트럭.)", "빠아아아앙—", "안 돼—!!");
                    On(st.onFinished, timer.Stop);
                    var fb = AddFlashback(st.gameObject, "회상5", "(몸을 던졌다.)", "(동생을 밀쳐내는 감촉. 쏟아지는 커피. 흩어지는 구슬.)", "………");
                    On(st.onFinished, fb.Play);
                    On(fb.onFinished, Exit(cur.Next).Go);
                    return true;
                }
            }
            return false;
        },
        After = () =>
        {
            var coffee = named["커피"].GetComponent<StoryChoice>();
            Hide(coffee.onFinished, named["동생"]);
            Show(coffee.onFinished, named["남자"]);

            var late = Script("늦었을 때", "……늦었다.", "(경적 소리만 길게.)", "…또… 늦었어…", "…이번엔. 이번엔 꼭.");
            late.onlyOnce = false;
            On(timer.onTimeUp, late.Play);
            On(late.onFinished, lastCheckpoint.RespawnPlayer);
        },
    };

    static Spec Stage5() => new Spec
    {
        Name = "05_Stage5_Choice", Music = "진실", Next = TitleScene,
        Dark = 0.25f, PlayerLight = 3f,
        Map = new[]
        {
            "#############",
            "#...........#",
            "#..P.....S..#",
            "#...........#",
            "#############",
        },
        Intro = new[]
        {
            "(하얀 곳. 멈춘 횡단보도. 허공에 걸린 커피 컵 두 개. 별처럼 떠 있는 구슬들.)",
            "…전부 기억났다.", "20년 전에 동생을 잃어버린 적은 없었다. 그건 내가 만든 이야기였다.",
            "그날, 동생은 커피를 사러 길을 건넜고— 나는 몸을 던졌고— 우리는 둘 다, 크게 다쳤다.",
            "병원도, 별관도, 상가도… 전부 내 머릿속이었어.", "(발소리. 그 남자가 걸어온다. 이번에는 사라지지 않는다.)",
        },
        Custom = (c, pos) =>
        {
            if (c != 'S') return false;
            // 선택 6-1 (동생을 조사하면 시작)
            var first = ChoiceAt("동생 (남자)", pos, new Color(1f, 0.6f, 0.75f), "동생", true,
                L("(남자가 천천히 모자를 벗는다.)", "(두꺼운 안경. 부스스한 머리. 코트 안에 하늘색 니트.)", "…동생이었다."), "…",
                new StoryChoice.Option { label = "\"…너였어?\"", lines = L("동생: 응.", "(늘 그렇듯, 조금 곤란한 얼굴로 웃는다.)"), extraIf = "대답", extraLines = L("동생: 처음에 내가 불렀을 때, 대답해 줬잖아.") },
                new StoryChoice.Option { label = "아무 말 없이 안는다", lines = L("동생: …야. 나 아직 할 말 많은데."), heart = 1, extraIf = "대답", extraLines = L("동생: 처음에 내가 불렀을 때, 대답해 줬잖아.") },
                new StoryChoice.Option { label = "\"왜 이제 왔어.\"", lines = L("동생: 계속 있었어. 네가 못 본 거지."), memory = 1, extraIf = "대답", extraLines = L("동생: 처음에 내가 불렀을 때, 대답해 줬잖아.") });
            first.linesAfterUsed = L("동생: …천천히 해.");

            // 선택 6-2 (최대 3개)
            var ask = ChoiceScript("물어볼 것", "(물어보고 싶은 게 있다.)",
                new StoryChoice.Option
                {
                    label = "괴물은 뭐였어?",
                    lines = L("동생: …너야. 네가 너한테 하는 말.", "동생: '늦었어, 네 탓이야.' 그거 전부 너 목소리였어."),
                    extraIf = "자책>=3", extraLines = L("동생: …너 그거 많이 없앴더라. 그러니까 많이 들었겠네.", "동생: 아니야. 하나도 네 탓 아니야."),
                },
                new StoryChoice.Option { label = "그 시체는 누구야?", showIf = "시체확인", lines = L("동생: …보지 마. 끝까지 보지 마.", "동생: 그건 네가 여기 두고 가야 하는 거야.") },
                new StoryChoice.Option { label = "매일 왔었어? 병원에.", lines = L("동생: 응. 307호. 하루도 안 빠졌어.", "동생: 편지도 매일 썼어. 네가 일어나면 읽으라고.") },
                new StoryChoice.Option { label = "그날, 왜 길 건너 커피였어?", guilt = 1, lines = L("동생: …2층 거는 네가 맛없다고 했잖아. 몇 달 전에.", "동생: 그거 기억하고 있었어. …바보같이.", "동생: 그러니까 내 탓이야. 너 아니야.") },
                new StoryChoice.Option { label = "성적표, 못 본 척했어.", showIf = "성적표덮음", lines = L("동생: …알아. 고마워.") },
                new StoryChoice.Option { label = "(성적표를 꺼낸다)", showIf = "32점 성적표", lines = L("동생: 야! 그걸 왜 가져와!", "(둘 다 웃음이 터졌다.)") },
                new StoryChoice.Option { label = "(안 읽은 편지를 꺼낸다)", showIf = "안읽은편지", heart = 1, lines = L("동생: 그거 안 읽었네. …괜찮아. 거기 쓴 말, 지금 해 줄게.", "동생: …고마워. 그리고 미안해. 그게 다야.") },
                new StoryChoice.Option { label = "…이제 됐어.", finish = true });
            ask.rounds = 3;
            ask.linesBefore = L("…왜 말 안 했어.", "동생: 말하면 네가 안 갈 것 같아서.", "동생: 이번엔 내가 앞에 가 보고 싶었어. 한 번쯤은. 네 길 알려 주는 거.");
            On(first.onFinished, ask.Play);

            // 선택 6-3
            var bead = ChoiceScript("별 구슬", "…다시 꿰어 줄래? 어릴 때처럼.",
                new StoryChoice.Option { label = "동생 팔찌에 꿰어 준다", lines = L("(떨리는 손으로 매듭을 지었다.)", "동생: 이제 잃어버려도 찾을 수 있다."), heart = 1, setFlag = "구슬꿰어줌", takeItem = "별 구슬" },
                new StoryChoice.Option { label = "내 손에 쥐고 있는다", lines = L("동생: …그래. 너 가져. 그거라도.") });
            bead.showIf = "별 구슬";
            bead.linesBefore = L("(주머니 속에서 하얀 별 구슬이 따뜻해졌다.)", "…혼자 열어서 미안해.", "동생: 괜찮아. 내가 열라고 했잖아.");
            On(ask.onFinished, bead.Play);

            // 선택 6-4
            var hanky = ChoiceScript("손수건", "(나무 아래서 주운 하얀 손수건.)",
                new StoryChoice.Option { label = "돌려준다", lines = L("동생: …울 거 같으니까 네가 가져."), heart = 1 },
                new StoryChoice.Option { label = "가지고 있는다" });
            hanky.showIf = "손수건";
            On(bead.onFinished, hanky.Play);

            // 선택 6-5 (마지막) + 엔딩 4개
            var endGo = new GameObject("마지막 선택");
            endGo.transform.SetParent(objects);
            var end = endGo.AddComponent<EndingChoice>();
            end.linesBefore = new[]
            {
                "(동생이 코트 안주머니에서 하얀 봉투를 꺼낸다. 겉에 아무것도 적혀 있지 않다.)",
                "동생: 마지막 편지야. 이거 열면, 너 깨어나.", "…너는?",
                "동생: 우리 둘 중에, 깨어날 수 있는 건 한 명뿐이래.", "동생: 받아, (닉네임). 부탁이야. 이번엔 내 말 들어.",
            };
            end.openGood.lines = new[]
            {
                "(편지를 받았다.)", "동생: 잘했어. 라면, 계란 터뜨린 거. 나 대신 먹어.", "동생: 이번엔 네가 늦지 않았어. 늦은 건 나야. …그러니까, 미안해하지 마.",
                "……", "(눈을 떴다. 하얀 천장. 소독약 냄새. 307호.)", "(옆 침대에 동생이 누워 있다.)", "삐————",
                "(동생은 나를 깨우러 왔고, 나를 깨운 뒤에, 그대로 잠들었다.)",
                "(며칠 뒤. 간호사가 상자를 건넸다. 매일 한 장씩 쓴 편지들. 그리고 뜯어진 빈 봉투 하나.)",
                "(나무 아래. 타임캡슐에 동생 팔찌와 빈 봉투를 넣고 묻었다.)", "…같이 연 걸로 하자.",
                "그날의 편지의 내용은 나는 아직도 모른다.", "…그래도, 누가 썼는지는 안다.",
            };
            end.openGuilt.lines = new[]
            {
                "(편지를 받았다.)", "동생: …미안해하지 마. 부탁이야.",
                "……", "(눈을 떴다. 하얀 천장. 307호.)", "(옆 침대에 동생이 누워 있다. 손을 뻗어도 닿지 않는다.)", "삐————",
                "(사람들이 뛰어 들어온다. 누군가 고개를 젓는다.)", "(빈 침대를 오래 바라보았다.)",
                "그날의 편지의 내용은 나는 아직도 모른다.",
            };
            end.giveGood.lines = new[]
            {
                "\"…너 가져.\"", "동생: 안 돼. 그러려고 여기까지 데려온 거 아니야.", "넌 맨날 나 따라왔잖아. 이번엔 네가 앞에 가.",
                "동생: …바보야.", "응. 알아.", "(세상이 하얗게 흩어진다.)", "동생: …(닉네임). 보여. 안경 없는데도 보여.",
                "……", "(동생이 눈을 떴다. 옆 침대는 비어 있다. 베개 위에 구슬 팔찌 하나.)",
                "(몇 달 뒤, 나무 아래. 아무도 없는데 풀이 한 사람만큼 눌려 있다.)", "(바람에 구슬 팔찌가 한 번, 짤랑.)",
                "그날의 편지의 내용은 아무도 모른다.",
            };
            end.giveForget.lines = new[]
            {
                "\"…너 가져.\"", "동생: …(닉네임).", "(세상이 하얗게 흩어진다.)",
                "……", "(동생이 눈을 떴다. 옆 침대는 비어 있다.)", "동생: …누가 있었던 것 같은데.",
                "(손목의 팔찌 하나만 만지작거린다.)",
                "그날의 편지의 내용은 아무도 모른다.", "그 편지를 누구에게 줬는지도.",
            };
            On(hanky.onFinished, end.Play);
            return true;
        },
    };

    static Spec TestRoom() => new Spec
    {
        Name = "99_TestRoom", Music = "", Next = "01_Stage1_Hospital",
        Dark = 0.05f, LightOn = 0.7f,
        Map = new[]
        {
            "##############################",
            "#....#...........#...........#",
            "#.s..#..L....l...#...L...f...#",
            "#....D.....C.........V...X...E",
            "#.P..#.....G.....#...........#",
            "#..k.#..B........#...C.......#",
            "##############################",
        },
        Intro = new[] { "(테스트 방) 방향키: 이동  Shift: 뛰기  E: 조사  I: 가방  F: 손전등  Esc: 일시정지", "먼저 노란 네모(스위치)를 켜 보세요." },
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'D':
                {
                    var door = LockedDoor(pos, "열쇠", new[] { "……?", "잠겨 있다." }, "철컥.", "문이 열린다.");
                    On(door.onWithoutItem, AddFlashback(door.gameObject, "회상1", "(회상 예시) …나는 이 방에 있었다.").Play);
                    return true;
                }
                case 'k':
                {
                    var it = Inspect("열쇠", pos, ItemColor, "열쇠", false, "(열쇠를 주웠다.)");
                    it.giveItem = "열쇠";
                    it.sound = "아이템";
                    Hide(it.onInteract, it.gameObject);
                    return true;
                }
                case 'f':
                {
                    var it = Inspect("손전등", pos, ItemColor, "손전등", false, "(손전등을 주웠다. F 키로 켜기)");
                    it.giveItem = "손전등";
                    Hide(it.onInteract, it.gameObject);
                    return true;
                }
                case 'l':
                {
                    var l = MakeLetter("편지", pos, "편지", "편지 (예시)", "(닉네임)…\n이걸 보고 있다면…\n나머지 편지를 찾아줘.");
                    l.askBeforeOpening = true;
                    l.effect = LetterEffect.SpeedUp;
                    l.linesAfterReading = new[] { "(몸이 가벼워졌다.)" };
                    return true;
                }
            }
            return false;
        },
    };

    // ═════════════ 장면 만들기 ═════════════

    static readonly Color Furniture = new Color(0.45f, 0.32f, 0.2f);
    static readonly Color ItemColor = new Color(1f, 0.85f, 0.2f);

    static Spec cur;
    static Sprite square;
    static TMP_FontAsset font;
    static int wallLayer;
    static Tile floorTile, wallTile, defaultFloor, defaultWall;
    static Light2D globalLight;

    // 장면마다 쓰는 타일 시트 (Assets/Art/Game/타일). 바닥 = 1행 1칸, 벽 = 2행 1칸.
    // shortcut: 장면 하나에 타일 한 종류 — 스테이지1의 어두운 방도 폐병원 타일. 방마다 바꾸려면 지도 글자를 늘린다.
    static readonly Dictionary<string, string> SceneTiles = new Dictionary<string, string>
    {
        { "10_Prologue", "H3" }, { "11_Chapter1", "H3" }, { "12_WaitingRoom", "H1" }, { "01_Stage1_Hospital", "H3" }, { "01b_Hospital_2F", "H2" }, { "01c_Hospital_1F", "H1" }, { "02_Stage2_Annex", "TILE_04_별관_집" },
        { "03_Stage3_Mall", "TILE_07_상가_어둠" }, { "04_Stage4_ThatDay", "TILE_08_그날_집" },
        { "05_Stage5_Choice", "TILE_09_하얀공간" }, { "99_TestRoom", "TILE_02_폐병원" },
    };

    static void UseSceneTiles(string scene)
    {
        floorTile = defaultFloor; wallTile = defaultWall;
        if (!SceneTiles.TryGetValue(scene, out var sheet)) return;
        var f = ArtLinker.TilePiece(sheet, 0, 0);
        var w = ArtLinker.TilePiece(sheet, 1, 0);
        if (f) floorTile = ArtTile("Assets/Art/Tiles/" + sheet + "_바닥.asset", f, Tile.ColliderType.None);
        if (w) wallTile = ArtTile("Assets/Art/Tiles/" + sheet + "_벽.asset", w, Tile.ColliderType.Grid);
    }

    // ───── 칸마다 타일: 바닥은 무늬 4종을 섞고, 벽은 아래가 바닥이면 앞면(1~4종), 아니면 어두운 윗면 ─────
    static readonly Dictionary<string, Tile[]> floorSets = new Dictionary<string, Tile[]>(), faceSets = new Dictionary<string, Tile[]>();
    static Tile wallTop;

    static string SheetAt(int row, int x) =>
        cur.TileAt?.Invoke(row, x) ?? (SceneTiles.TryGetValue(cur.Name, out var s) ? s : null);

    static Tile[] Set(Dictionary<string, Tile[]> cache, string sheet, int tileRow, string label, Tile.ColliderType col)
    {
        if (sheet == null) return null;
        if (cache.TryGetValue(sheet, out var set)) return set;
        var list = new List<Tile>();
        for (int i = 0; i < 4; i++)
        {
            var sp = ArtLinker.TilePiece(sheet, tileRow, i);
            if (sp) list.Add(ArtTile($"Assets/Art/Tiles/{sheet}_{label}{i}.asset", sp, col));
        }
        return cache[sheet] = list.Count > 0 ? list.ToArray() : null;
    }

    // 같은 칸은 늘 같은 무늬 (다시 만들어도 안 바뀜). 첫 무늬가 절반 넘게 나온다.
    static int Pick(int row, int x, int n)
    {
        if (n <= 1) return 0;
        int h = Mathf.Abs(((row * 73856093) ^ (x * 19349663)) % 100);
        return h < 55 ? 0 : 1 + h % (n - 1);
    }

    static Tile FloorAt(int row, int x)
    {
        if (Hosp.TryGetValue(SheetAt(row, x) ?? "", out var hs)) return HospFloor(hs, row, x);
        var set = Set(floorSets, SheetAt(row, x), 0, "바닥", Tile.ColliderType.None);
        return set == null ? floorTile : set[Pick(row, x, set.Length)];
    }

    static Tile WallAt(int row, int x)
    {
        bool floorBelow = row + 1 < cur.Map.Length && x < cur.Map[row + 1].Length && "# ".IndexOf(cur.Map[row + 1][x]) < 0;
        if (Hosp.TryGetValue(SheetAt(floorBelow ? row + 1 : row, x) ?? "", out var hw)) return HospWall(hw, row, x, floorBelow);
        if (!floorBelow)
        {
            if (!wallTop) wallTop = ArtTileColored("Assets/Art/Tiles/벽윗면.asset", new Color(0.07f, 0.08f, 0.11f));
            return wallTop;
        }
        // 벽 앞면은 아래 칸(방 안) 쪽 시트를 따른다
        var set = Set(faceSets, SheetAt(row + 1, x), 1, "벽", Tile.ColliderType.Grid);
        return set == null ? wallTile : set[Pick(row, x, set.Length)];
    }

    static Tile ArtTileColored(string path, Color color)
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (!tile) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, path); }
        tile.sprite = square;
        tile.color = color;
        tile.colliderType = Tile.ColliderType.Grid;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    // ───── 장식 가구: 지도 글자 → 그림 이름(GameArt), 막힘 여부 ─────
    struct DecorArt { public string art; public bool solid; public DecorArt(string a, bool s) { art = a; solid = s; } }
    static readonly Dictionary<char, DecorArt> Decor = new Dictionary<char, DecorArt>
    {
        // 어두운 방
        { '|', new DecorArt("OBJ_책장", true) }, { '(', new DecorArt("TILE_01_어두운방_r3c0", true) },
        { ')', new DecorArt("TILE_01_어두운방_r3c1", true) }, { '[', new DecorArt("TILE_01_어두운방_r3c2", true) },
        { ']', new DecorArt("TILE_01_어두운방_r3c3", true) },
        // 폐병원
        { '=', new DecorArt("PROP_병실_0", true) }, { '^', new DecorArt("PROP_처치실_6", true) },
        { '!', new DecorArt("PROP_병실_4", true) }, { '+', new DecorArt("PROP_로비_0", true) },
        { '&', new DecorArt("PROP_간호사실_3", true) }, { '%', new DecorArt("PROP_병실_6", true) },
        { '$', new DecorArt("PROP_검사실_3", true) }, { '?', new DecorArt("PROP_로비_6", true) },
        // 별관 · 상가 · 집 (다음 장 지도에서 씀)
        { '{', new DecorArt("TILE_04_별관_집_r3c0", true) }, { '}', new DecorArt("TILE_04_별관_집_r3c2", true) },
        { ';', new DecorArt("TILE_07_상가_어둠_r3c1", true) }, { ':', new DecorArt("TILE_07_상가_어둠_r3c2", true) },
        { '/', new DecorArt("TILE_07_상가_어둠_r3c3", true) }, { '*', new DecorArt("TILE_07_상가_어둠_r3c0", false) },
        { '@', new DecorArt("PROP_로비_8", true) }, { '`', new DecorArt("TILE_08_그날_집_r3c1", true) },
        // 바닥 얼룩 (안 막힘)
        { '~', new DecorArt("DECAL_바닥_6", false) },
    };
    static readonly string DecorSolid = new string(Decor.Where(kv => kv.Value.solid).Select(kv => kv.Key).ToArray());

    static Tile ArtTile(string path, Sprite sprite, Tile.ColliderType collider)
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (!tile) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, path); }
        tile.sprite = sprite;
        tile.color = Color.white;
        tile.colliderType = collider;
        EditorUtility.SetDirty(tile);
        return tile;
    }
    static GameObject player;
    static Transform objects;
    static GameTimer timer;
    static Image batteryBar;
    static Checkpoint lastCheckpoint;
    static Dictionary<string, GameObject> named;
    static List<Interactable> bandages;
    static SortedDictionary<char, Vector2> manSpots;

    static void Prepare()
    {
        foreach (var d in new[] { "Assets/Resources", "Assets/Art/Placeholder", "Assets/Art/Tiles", "Assets/Scenes", "Assets/Fonts" })
            Directory.CreateDirectory(d);
        square = MakePlaceholderSprite();
        font = MakeGameArt().font;
        MakeGameSound();
        floorTile = defaultFloor = MakeTile(FloorTilePath, new Color(0.25f, 0.27f, 0.25f), Tile.ColliderType.None);
        wallTile = defaultWall = MakeTile(WallTilePath, new Color(0.55f, 0.55f, 0.6f), Tile.ColliderType.Grid);
        wallLayer = EnsureLayer("Walls");
    }

    static void BuildScene(Spec spec)
    {
        cur = spec;
        pendingLights.Clear();
        UseSceneTiles(spec.Name);
        named = new Dictionary<string, GameObject>();
        bandages = new List<Interactable>();
        manSpots = new SortedDictionary<char, Vector2>();
        lastCheckpoint = null;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        globalLight = new GameObject("전체 조명").AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = spec.Dark;

        var hearts = BuildGameUI();

        var grid = new GameObject("맵").AddComponent<Grid>();
        var tileArt = grid.gameObject.AddComponent<TileArt>();
        tileArt.floorTile = floorTile;
        tileArt.wallTile = wallTile;
        var floor = MakeTilemap("바닥", grid.transform, -10, false);
        var walls = MakeTilemap("벽", grid.transform, -5, true);
        walls.gameObject.layer = wallLayer;
        objects = new GameObject("물건").transform;

        // 주인공 먼저 (다른 물건이 주인공을 참조하므로)
        for (int row = 0; row < spec.Map.Length; row++)
        {
            int x = spec.Map[row].IndexOf('P');
            if (x >= 0) player = MakePlayer(CellPos(row, x), hearts);
        }

        for (int row = 0; row < spec.Map.Length; row++)
        {
            string line = spec.Map[row];
            for (int x = 0; x < line.Length; x++)
            {
                char c = line[x];
                if (c == ' ') continue;
                var cell = new Vector3Int(x, spec.Map.Length - 1 - row, 0);
                if (c == '#') { walls.SetTile(cell, WallAt(row, x)); continue; }
                floor.SetTile(cell, FloorAt(row, x));
                var pos = CellPos(row, x);
                if (c == '.') Clutter(row, x, pos);
                if (spec.Custom != null && spec.Custom(c, pos)) continue;
                PlaceCommon(c, pos, row, x, walls, cell);
            }
        }

        PlaceLights();
        var mapGrid = grid.gameObject.AddComponent<MapGrid>();
        mapGrid.rows = spec.Map;
        mapGrid.blocked = GuardBlocked + DecorSolid;
        if (manSpots.Count > 0) MakeGuideMan();
        foreach (var it in bandages)
        {
            On(it.onInteract, player.GetComponent<Bleeding>().Stop);
            Hide(it.onInteract, it.gameObject);
        }
        spec.After?.Invoke();

        if (spec.Intro != null && spec.Intro.Length > 0)
        {
            var intro = Script("시작 대사", spec.Intro);
            intro.playOnStart = true;
            if (spec.IntroChoice != null) On(intro.onFinished, spec.IntroChoice().Play);
        }
        new GameObject("배경음악").AddComponent<SceneMusic>().music = spec.Music;
        if (spec.Headache) new GameObject("두통").AddComponent<Headache>();
        MakeCamera(player.transform, true);

        EditorSceneManager.SaveScene(scene, PathOf(spec.Name));
    }

    static Vector2 CellPos(int row, int x) => new Vector2(x + 0.5f, cur.Map.Length - 1 - row + 0.5f);

    static void PlaceCommon(char c, Vector2 pos, int row, int x, Tilemap walls, Vector3Int cell)
    {
        switch (c)
        {
            case 'C':
            {
                var go = new GameObject("체크포인트");
                go.transform.SetParent(objects);
                go.transform.position = pos;
                Trigger(go, 1f);
                lastCheckpoint = go.AddComponent<Checkpoint>();
                break;
            }
            case 'L':
            {
                var go = Obj("사물함", pos, new Color(0.3f, 0.45f, 0.55f), "사물함", 0, objects);
                go.AddComponent<BoxCollider2D>();
                Trigger(go, 1.8f);
                go.AddComponent<HideSpot>();
                break;
            }
            case 'B':
            {
                var it = Inspect("붕대", pos, Color.white, "붕대", false, "붕대다.", "…이걸로 지혈하면…", "(팔을 단단히 감쌌다. 피가 멈췄다.)");
                it.sound = "아이템";
                bandages.Add(it);
                break;
            }
            case 's':
                MakeSwitch(pos);
                break;
            case 'D':
            {
                var door = Obj("문", pos, Furniture, "문", 0, objects);
                door.layer = wallLayer;
                door.AddComponent<BoxCollider2D>();
                Trigger(door, 1.8f);
                var it = door.AddComponent<Interactable>();
                it.lines = new[] { "(문을 열었다.)" };
                it.sound = "문열림";
                Hide(it.onInteract, door);
                break;
            }
            case 'E':
            {
                walls.SetTile(cell + Vector3Int.right, wallTile);
                var go = new GameObject("출구");
                go.transform.SetParent(objects);
                go.transform.position = pos;
                Trigger(go, 1f);
                go.AddComponent<SceneExit>().sceneName = cur.Next;
                break;
            }
            case 'G': MakeGuard(pos, row, x, false, false); break;
            case 'V': MakeGuard(pos, row, x, true, false); break;
            case 'X': MakeGuard(pos, row, x, false, true); break;
            case 'Y': MakeGuard(pos, row, x, true, true); break;
            case '0':
            {
                var door = Obj("문", pos, Furniture, "OBJ_문", 0, objects);
                door.layer = wallLayer;
                door.AddComponent<BoxCollider2D>();
                Trigger(door, 1.8f);
                var it = door.AddComponent<Interactable>();
                it.lines = new[] { "(문을 열었다.)" };
                it.sound = "문열림";
                Hide(it.onInteract, door);
                break;
            }
            default:
                if (c >= '1' && c <= '9') manSpots[c] = pos;
                else if (Decor.TryGetValue(c, out var d))
                {
                    var go = Obj(d.art, pos, Furniture, d.art, d.solid ? 1 : -1, objects);
                    if (d.solid) { go.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.9f); go.layer = wallLayer; }
                }
                break;
        }
    }

    // ───────────── 물건 만들기 도우미 ─────────────

    static Interactable Inspect(string name, Vector2 pos, Color color, string art, bool solid, params string[] lines)
    {
        var go = Obj(name, pos, color, art, 0, objects);
        if (solid) go.AddComponent<BoxCollider2D>();
        Trigger(go, solid ? 1.8f : 1.4f);
        var it = go.AddComponent<Interactable>();
        it.lines = lines;
        return it;
    }

    static Interactable LockedDoor(Vector2 pos, string item, string[] withoutItem, params string[] lines)
    {
        var it = Inspect("잠긴 문", pos, Furniture, "문", true, lines);
        it.gameObject.layer = wallLayer;
        it.requiredItem = item;
        it.linesWithoutItem = withoutItem;
        it.sound = "문열림";
        Hide(it.onInteract, it.gameObject);
        return it;
    }

    static Interactable MakeSwitch(Vector2 pos)
    {
        var it = Inspect("전등 스위치", pos, new Color(0.9f, 0.9f, 0.5f), "전등 스위치", false, "찰칵.");
        var sw = it.gameObject.AddComponent<LightSwitch>();
        sw.globalLight = globalLight;
        sw.onIntensity = cur.LightOn;
        it.onlyOnce = true;
        it.linesAfterUsed = new[] { "불은 이미 켜져 있다." };
        it.sound = "스위치";
        On(it.onInteract, sw.TurnOn);
        return it;
    }

    static Letter MakeLetter(string name, Vector2 pos, string art, string title, string body)
    {
        var go = Obj(name, pos, new Color(0.95f, 0.95f, 0.85f), art, 0, objects);
        Trigger(go, 1.4f);
        var l = go.AddComponent<Letter>();
        l.title = title;
        l.body = body;
        return l;
    }

    static Flashback AddFlashback(GameObject go, string picture, params string[] lines)
    {
        var fb = go.AddComponent<Flashback>();
        fb.pictureName = picture;
        fb.lines = lines;
        return fb;
    }

    // 밟으면 나오는 대사
    static StoryTrigger Talk(string name, Vector2 pos, float size, params string[] lines)
    {
        var st = Script(name, lines);
        st.transform.position = pos;
        Trigger(st.gameObject, size);
        return st;
    }

    // 이벤트로만 나오는 대사
    static StoryTrigger Script(string name, params string[] lines)
    {
        var go = new GameObject(name);
        go.transform.SetParent(objects);
        var st = go.AddComponent<StoryTrigger>();
        st.lines = lines;
        return st;
    }

    static string[] L(params string[] lines) => lines;

    // 보이는 물건 + 선택지 (E 로 조사)
    static StoryChoice ChoiceAt(string name, Vector2 pos, Color color, string art, bool solid, string[] linesBefore, string question, params StoryChoice.Option[] options)
    {
        var go = Obj(name, pos, color, art, 0, objects);
        if (solid) go.AddComponent<BoxCollider2D>();
        Trigger(go, solid ? 1.8f : 1.4f);
        var ch = go.AddComponent<StoryChoice>();
        ch.linesBefore = linesBefore;
        ch.question = question;
        ch.options = options;
        return ch;
    }

    // 밟으면 나오는 선택지 (안 보임)
    static StoryChoice ChoiceTouch(string name, Vector2 pos, float size, string question, params StoryChoice.Option[] options)
    {
        var ch = ChoiceScript(name, question, options);
        ch.transform.position = pos;
        Trigger(ch.gameObject, size);
        ch.playOnTouch = true;
        return ch;
    }

    // 이벤트로만 나오는 선택지 (안 보임)
    static StoryChoice ChoiceScript(string name, string question, params StoryChoice.Option[] options)
    {
        var go = new GameObject("선택: " + name);
        go.transform.SetParent(objects);
        var ch = go.AddComponent<StoryChoice>();
        ch.question = question;
        ch.options = options;
        return ch;
    }

    static SceneExit Exit(string scene)
    {
        var go = new GameObject("다음 스테이지로");
        go.transform.SetParent(objects);
        var ex = go.AddComponent<SceneExit>();
        ex.sceneName = scene;
        return ex;
    }

    static void On(UnityEvent e, UnityAction a) => UnityEventTools.AddPersistentListener(e, a);
    static void Hide(UnityEvent e, GameObject go) => UnityEventTools.AddBoolPersistentListener(e, go.SetActive, false);
    static void Show(UnityEvent e, GameObject go) => UnityEventTools.AddBoolPersistentListener(e, go.SetActive, true);

    // ───────────── 캐릭터 ─────────────

    static GameObject MakePlayer(Vector2 pos, Image[] hearts)
    {
        var go = Obj("주인공", pos, new Color(0.3f, 0.6f, 1f), "주인공", 5, null);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        go.AddComponent<CircleCollider2D>().radius = 0.3f;
        go.AddComponent<PlayerController>();
        go.AddComponent<Health>().hearts = hearts;
        var bleed = go.AddComponent<Bleeding>();
        bleed.placeholderDrop = square;
        bleed.isBleeding = cur.Bleeding;

        var light = new GameObject("주인공 빛").AddComponent<Light2D>();
        light.transform.SetParent(go.transform, false);
        light.lightType = Light2D.LightType.Point;
        light.pointLightOuterRadius = cur.PlayerLight;
        light.pointLightInnerRadius = 0.3f;
        light.intensity = 0.7f;

        var beam = new GameObject("손전등 빛").AddComponent<Light2D>();
        beam.transform.SetParent(go.transform, false);
        beam.lightType = Light2D.LightType.Point;
        beam.pointLightOuterRadius = 5f;
        beam.pointLightInnerRadius = 0.5f;
        beam.pointLightOuterAngle = 50f;
        beam.pointLightInnerAngle = 30f;
        beam.intensity = 1.2f;
        var fl = go.AddComponent<Flashlight>();
        fl.beam = beam;
        fl.wallMask = 1 << wallLayer;
        fl.batteryBar = batteryBar;
        return go;
    }

    static GameObject MakeGuard(Vector2 pos, int row, int x, bool vertical, bool monster)
    {
        string label = monster ? "괴물" : "경비원";
        var go = Obj(label, pos, monster ? new Color(0.6f, 0.2f, 0.8f) : new Color(0.9f, 0.25f, 0.25f), label, 5, null);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        go.AddComponent<CircleCollider2D>().radius = 0.3f;
        var guard = go.AddComponent<GuardAI>();
        guard.wallMask = 1 << wallLayer;
        if (monster)
        {
            guard.patrolSpeed = 2f;
            guard.chaseSpeed = 3.6f;
            guard.viewDistance = 4.5f;
            guard.hearRunDistance = 4f;
            guard.coneColor = new Color(0.8f, 0.3f, 1f, 0.2f);
            guard.respawnAfterHit = false;
            guard.ghostly = false;
            go.AddComponent<Monster>();
        }

        // 순찰: 벽/문에 닿을 때까지 양쪽 끝
        var route = new GameObject(label + " 순찰 지점").transform;
        route.SetParent(objects);
        int a = vertical ? row : x, b = a;
        while (!Blocked(vertical ? a - 1 : row, vertical ? x : a - 1)) a--;
        while (!Blocked(vertical ? b + 1 : row, vertical ? x : b + 1)) b++;
        guard.waypoints = new[] { Point(route, a, row, x, vertical), Point(route, b, row, x, vertical) };

        var alert = Obj("느낌표", pos + Vector2.up * 0.9f, Color.yellow, "느낌표", 10, go.transform);
        alert.transform.localScale = Vector3.one * 0.4f;
        alert.SetActive(false);
        guard.alertIcon = alert;

        var cone = new GameObject("시야", typeof(MeshFilter), typeof(MeshRenderer));
        cone.transform.SetParent(go.transform, false);
        cone.GetComponent<MeshRenderer>().sharedMaterial = ConeMaterial();
        guard.visionCone = cone.GetComponent<MeshFilter>();
        return go;
    }

    static Transform Point(Transform parent, int i, int row, int x, bool vertical)
    {
        var t = new GameObject("지점").transform;
        t.SetParent(parent);
        t.position = vertical ? CellPos(i, x) : CellPos(row, i);
        return t;
    }

    static bool Blocked(int row, int x) =>
        row < 0 || row >= cur.Map.Length || x < 0 || x >= cur.Map[row].Length || (GuardBlocked + DecorSolid).IndexOf(cur.Map[row][x]) >= 0;

    // 경비원이 못 지나가는 글자: 벽·문·출구·사물함·빈칸·구멍·층 장치(가구처럼 막히는 것)
    const string GuardBlocked = "#DERL 0OTUJWKFlHMIQRNqnuzeij";

    static void MakeGuideMan()
    {
        var spots = new List<Transform>();
        var parent = new GameObject("남자가 서는 자리").transform;
        parent.SetParent(objects);
        foreach (var p in manSpots.Values)
        {
            var t = new GameObject("자리").transform;
            t.SetParent(parent);
            t.position = p;
            spots.Add(t);
        }
        var man = Obj("길 안내하는 남자", spots[0].position, new Color(0.1f, 0.1f, 0.1f), "길 안내하는 남자", 5, null);
        man.AddComponent<GuideMan>().spots = spots.ToArray();
    }

    static void MakeCamera(Transform target, bool follow)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = new Vector3(target ? target.position.x : 0, target ? target.position.y : 0, -10);
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.625f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        go.AddComponent<AudioListener>();
        if (!follow) return;
        go.AddComponent<CameraFollow>().target = target;
        var ppc = go.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 32;
        ppc.refResolutionX = 640;
        ppc.refResolutionY = 360;
    }

    // ═════════════ 화면(UI) ═════════════

    static Image[] BuildGameUI()
    {
        var canvasGo = MakeCanvas("화면 UI");
        var root = canvasGo.transform;

        // 하트
        var hearts = new Image[3];
        for (int i = 0; i < 3; i++)
            hearts[i] = Img(UI("하트 " + (i + 1), root, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20 + i * 48, -60), new Vector2(60 + i * 48, -20)), Color.red);

        // 손전등 배터리 (손전등을 얻으면 보임)
        var batt = UI("배터리", root, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -90), new Vector2(160, -70));
        Img(batt, new Color(0, 0, 0, 0.6f));
        batteryBar = Img(UI("남은 양", batt, Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3)), new Color(1f, 0.9f, 0.4f));
        batteryBar.sprite = square;
        batteryBar.type = Image.Type.Filled;
        batteryBar.fillMethod = Image.FillMethod.Horizontal;
        batteryBar.gameObject.AddComponent<ArtSlot>().artName = "배터리";
        batt.gameObject.SetActive(false);

        // 시계 (스테이지4)
        var tPanel = UI("시계", root, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-200, -70), new Vector2(-20, -20));
        Img(tPanel, new Color(0, 0, 0, 0.7f));
        timer = canvasGo.AddComponent<GameTimer>();
        timer.panel = tPanel.gameObject;
        timer.clock = Text(UI("글", tPanel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), "15:30", 34, TextAlignmentOptions.Center);

        // 회상 그림 (대화창보다 아래)
        var picture = Img(UI("회상 그림", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), Color.white);
        picture.preserveAspect = true;

        // 대화창
        var dPanel = UI("대화창", root, new Vector2(0.1f, 0.03f), new Vector2(0.9f, 0.28f), Vector2.zero, Vector2.zero);
        Img(dPanel, new Color(0, 0, 0, 0.85f));
        dPanel.gameObject.AddComponent<ArtSlot>().artName = "대화창";
        var dm = canvasGo.AddComponent<DialogueManager>();
        dm.panel = dPanel.gameObject;
        dm.text = Text(UI("글", dPanel, Vector2.zero, Vector2.one, new Vector2(28, 20), new Vector2(-28, -20)), "", 30, TextAlignmentOptions.TopLeft);

        // 선택지
        var cPanel = UI("선택지", root, new Vector2(0.22f, 0.3f), new Vector2(0.78f, 0.92f), Vector2.zero, Vector2.zero);
        Img(cPanel, new Color(0, 0, 0, 0.9f));
        var choice = canvasGo.AddComponent<ChoiceUI>();
        choice.panel = cPanel.gameObject;
        choice.question = Text(UI("질문", cPanel, new Vector2(0, 0.82f), Vector2.one, new Vector2(20, 0), new Vector2(-20, -10)), "", 26, TextAlignmentOptions.Center);
        choice.buttons = new Button[6];
        choice.labels = new TMP_Text[6];
        for (int i = 0; i < 6; i++)
        {
            float top = 0.8f - i * 0.13f;
            choice.buttons[i] = MakeButton(cPanel, "버튼" + (i + 1), new Vector2(0.05f, top - 0.11f), new Vector2(0.95f, top), out choice.labels[i]);
        }

        // 번호 자물쇠
        var pwPanel = UI("번호 자물쇠", root, new Vector2(0.32f, 0.35f), new Vector2(0.68f, 0.7f), Vector2.zero, Vector2.zero);
        Img(pwPanel, new Color(0, 0, 0, 0.92f));
        var pw = canvasGo.AddComponent<PasswordUI>();
        pw.panel = pwPanel.gameObject;
        pw.prompt = Text(UI("질문", pwPanel, new Vector2(0, 0.72f), Vector2.one, new Vector2(20, 0), new Vector2(-20, -10)), "", 28, TextAlignmentOptions.Center);
        pw.display = Text(UI("번호", pwPanel, new Vector2(0, 0.3f), new Vector2(1, 0.72f), Vector2.zero, Vector2.zero), "_ _ _ _", 56, TextAlignmentOptions.Center);
        Text(UI("안내", pwPanel, Vector2.zero, new Vector2(1, 0.25f), Vector2.zero, Vector2.zero), "숫자키 입력   Backspace 지우기   Enter 확인   Esc 취소", 18, TextAlignmentOptions.Center);

        // 잠깐 뜨는 글 (괴물 목소리 등, 게임은 안 멈춤)
        var sub = canvasGo.AddComponent<Subtitle>();
        sub.text = Text(UI("잠깐 글", root, new Vector2(0.1f, 0.78f), new Vector2(0.9f, 0.95f), Vector2.zero, Vector2.zero), "", 30, TextAlignmentOptions.Center);
        sub.text.raycastTarget = false;

        // 편지
        var lPanel = UI("편지 화면", root, new Vector2(0.25f, 0.06f), new Vector2(0.75f, 0.94f), Vector2.zero, Vector2.zero);
        Img(lPanel, new Color(0.93f, 0.89f, 0.8f));
        lPanel.gameObject.AddComponent<ArtSlot>().artName = "편지지";
        var lv = canvasGo.AddComponent<LetterView>();
        lv.panel = lPanel.gameObject;
        lv.title = Text(UI("제목", lPanel, new Vector2(0, 0.88f), Vector2.one, new Vector2(30, 0), new Vector2(-30, -20)), "", 32, TextAlignmentOptions.Center);
        lv.body = Text(UI("내용", lPanel, Vector2.zero, new Vector2(1, 0.88f), new Vector2(40, 60), new Vector2(-40, -10)), "", 28, TextAlignmentOptions.TopLeft);
        var hint = Text(UI("닫기 안내", lPanel, Vector2.zero, new Vector2(1, 0.08f), Vector2.zero, Vector2.zero), "E: 닫기", 20, TextAlignmentOptions.Center);
        lv.title.color = lv.body.color = hint.color = new Color(0.2f, 0.15f, 0.1f);

        // 가방
        var iPanel = UI("가방", root, new Vector2(0.72f, 0.3f), new Vector2(0.98f, 0.88f), Vector2.zero, Vector2.zero);
        Img(iPanel, new Color(0, 0, 0, 0.85f));
        var inv = canvasGo.AddComponent<InventoryUI>();
        inv.panel = iPanel.gameObject;
        inv.list = Text(UI("목록", iPanel, Vector2.zero, Vector2.one, new Vector2(20, 20), new Vector2(-20, -20)), "", 24, TextAlignmentOptions.TopLeft);

        // 일시정지
        var pPanel = UI("일시정지", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Img(pPanel, new Color(0, 0, 0, 0.75f));
        Text(UI("글", pPanel, new Vector2(0.3f, 0.6f), new Vector2(0.7f, 0.75f), Vector2.zero, Vector2.zero), "일시정지", 44, TextAlignmentOptions.Center);
        var pause = canvasGo.AddComponent<PauseMenu>();
        pause.panel = pPanel.gameObject;
        pause.resumeButton = MakeButton(pPanel, "계속하기", new Vector2(0.4f, 0.42f), new Vector2(0.6f, 0.52f), out var l1);
        pause.titleButton = MakeButton(pPanel, "제목으로", new Vector2(0.4f, 0.28f), new Vector2(0.6f, 0.38f), out var l2);
        l1.text = "계속하기";
        l2.text = "제목으로";

        // 흰 번쩍임 (회상)
        var flashRt = UI("흰 화면", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Img(flashRt, Color.white).raycastTarget = false;
        var flash = flashRt.gameObject.AddComponent<CanvasGroup>();
        flash.blocksRaycasts = false;
        var fb = canvasGo.AddComponent<FlashbackUI>();
        fb.whiteFlash = flash;
        fb.picture = picture;

        MakeFader(canvasGo);
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        return hearts;
    }

    static void BuildTitle()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MakeCamera(null, false);
        var canvasGo = MakeCanvas("제목 UI");
        var root = canvasGo.transform;

        var bg = Img(UI("배경", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), new Color(0.05f, 0.06f, 0.1f));
        bg.gameObject.AddComponent<ArtSlot>().artName = "제목 배경";
        Text(UI("제목", root, new Vector2(0.1f, 0.65f), new Vector2(0.9f, 0.85f), Vector2.zero, Vector2.zero), "남겨진 편지", 80, TextAlignmentOptions.Center);

        var res = new TMP_DefaultControls.Resources();
        var inputGo = TMP_DefaultControls.CreateInputField(res);
        inputGo.name = "닉네임 입력";
        Place(inputGo, root, new Vector2(0.35f, 0.47f), new Vector2(0.65f, 0.55f));
        var input = inputGo.GetComponent<TMP_InputField>();
        ((TMP_Text)input.placeholder).text = "이름을 입력하세요 (최대 10자)";
        foreach (var t in inputGo.GetComponentsInChildren<TMP_Text>(true)) { if (font) t.font = font; t.fontSize = 26; }

        var ts = canvasGo.AddComponent<TitleScreen>();
        ts.nicknameInput = input;
        ts.firstScene = PrologueScene;   // 새 스토리(v2)는 프롤로그부터
        ts.startButton = TitleButton(root, "새로 시작", new Vector2(0.4f, 0.33f), new Vector2(0.6f, 0.42f));
        ts.continueButton = TitleButton(root, "이어하기", new Vector2(0.4f, 0.21f), new Vector2(0.6f, 0.30f));
        ts.endingsText = Text(UI("엔딩", root, new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.12f), Vector2.zero, Vector2.zero), "", 24, TextAlignmentOptions.Center);

        MakeFader(canvasGo);
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        EditorSceneManager.SaveScene(scene, PathOf(TitleScene));
    }

    static Button TitleButton(Transform parent, string label, Vector2 aMin, Vector2 aMax)
    {
        var go = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
        go.name = label;
        Place(go, parent, aMin, aMax);
        var t = go.GetComponentInChildren<TMP_Text>();
        t.text = label;
        t.fontSize = 30;
        t.color = Color.black;
        if (font) t.font = font;
        return go.GetComponent<Button>();
    }

    static void Place(GameObject go, Transform parent, Vector2 aMin, Vector2 aMax)
    {
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static GameObject MakeCanvas(string name)
    {
        var canvasGo = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<FontApplier>();
        return canvasGo;
    }

    static void MakeFader(GameObject canvasGo)
    {
        var rt = UI("검은 화면", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Img(rt, Color.black).raycastTarget = false;
        var cg = rt.gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        canvasGo.AddComponent<Fader>().black = cg;
    }

    static RectTransform UI(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
        return rt;
    }

    static Image Img(RectTransform rt, Color c)
    {
        var i = rt.gameObject.AddComponent<Image>();
        i.color = c;
        return i;
    }

    static TextMeshProUGUI Text(RectTransform rt, string s, float size, TextAlignmentOptions align)
    {
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (font) t.font = font;
        t.text = s;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        return t;
    }

    static Button MakeButton(RectTransform parent, string name, Vector2 aMin, Vector2 aMax, out TMP_Text label)
    {
        var rt = UI(name, parent, aMin, aMax, Vector2.zero, Vector2.zero);
        Img(rt, new Color(0.25f, 0.25f, 0.3f));
        var b = rt.gameObject.AddComponent<Button>();
        label = Text(UI("글", rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), "", 26, TextAlignmentOptions.Center);
        return b;
    }

    // ═════════════ 에셋 ═════════════

    static GameObject Obj(string name, Vector2 pos, Color color, string artName, int order, Transform parent)
    {
        var go = new GameObject(name);
        if (parent) go.transform.SetParent(parent);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = color;
        sr.sortingOrder = order;
        go.AddComponent<ArtSlot>().artName = artName;
        return go;
    }

    static void Trigger(GameObject go, float size)
    {
        var c = go.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        c.size = Vector2.one * size;
    }

    static Tilemap MakeTilemap(string name, Transform parent, int order, bool solid)
    {
        var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(parent);
        go.GetComponent<TilemapRenderer>().sortingOrder = order;
        if (solid) go.AddComponent<TilemapCollider2D>();
        return go.GetComponent<Tilemap>();
    }

    static Sprite MakePlaceholderSprite()
    {
        if (!File.Exists(PlaceholderPath))
        {
            var tex = new Texture2D(32, 32);
            tex.SetPixels(Enumerable.Repeat(Color.white, 32 * 32).ToArray());
            File.WriteAllBytes(PlaceholderPath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(PlaceholderPath);
            var imp = (TextureImporter)AssetImporter.GetAtPath(PlaceholderPath);
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 32;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderPath);
    }

    static Material ConeMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ConeMatPath);
        if (mat) return mat;
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, ConeMatPath);
        return mat;
    }

    static Tile MakeTile(string path, Color color, Tile.ColliderType collider)
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile) return tile;
        tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = square;
        tile.color = color;
        tile.colliderType = collider;
        AssetDatabase.CreateAsset(tile, path);
        return tile;
    }

    static GameArt MakeGameArt()
    {
        var art = AssetDatabase.LoadAssetAtPath<GameArt>(ArtPath);
        if (!art)
        {
            art = ScriptableObject.CreateInstance<GameArt>();
            AssetDatabase.CreateAsset(art, ArtPath);
        }
        // 빠진 칸만 추가 (이미 넣은 그림은 그대로)
        foreach (var n in CharacterNames)
            if (art.FindCharacter(n) == null) art.characters.Add(new GameArt.Character { name = n });
        foreach (var n in ItemNames)
            if (!art.items.Exists(i => i.name == n)) art.items.Add(new GameArt.Item { name = n });
        if (!art.font) art.font = MakeFontAsset();
        EditorUtility.SetDirty(art);
        return art;
    }

    static void MakeGameSound()
    {
        var set = AssetDatabase.LoadAssetAtPath<GameSound>(SoundPath);
        if (!set)
        {
            set = ScriptableObject.CreateInstance<GameSound>();
            AssetDatabase.CreateAsset(set, SoundPath);
        }
        foreach (var n in EffectNames)
            if (!set.effects.Exists(c => c.name == n)) set.effects.Add(new GameSound.Clip { name = n });
        foreach (var n in MusicNames)
            if (!set.music.Exists(c => c.name == n)) set.music.Add(new GameSound.Clip { name = n, volume = 0.6f });
        EditorUtility.SetDirty(set);
    }

    // Assets/Fonts 에 넣은 한글 폰트(.ttf/.otf)로 TextMeshPro 폰트를 만든다.
    static TMP_FontAsset MakeFontAsset()
    {
        var existing = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/Fonts" });
        if (existing.Length > 0) return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(existing[0]));

        var ttf = AssetDatabase.FindAssets("t:Font", new[] { "Assets/Fonts" });
        if (ttf.Length == 0)
        {
            Debug.LogWarning("[남겨진편지] Assets/Fonts 에 한글 폰트(.ttf)가 없습니다. 넣고 메뉴를 다시 누르면 한글이 나옵니다.");
            return null;
        }
        var src = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(ttf[0]));
        var fa = TMP_FontAsset.CreateFontAsset(src);
        fa.name = src.name + " SDF";
        AssetDatabase.CreateAsset(fa, "Assets/Fonts/" + fa.name + ".asset");
        fa.atlasTextures[0].name = fa.name + " Atlas";
        AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        fa.material.name = fa.name + " Material";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        AssetDatabase.SaveAssets();
        return fa;
    }

    static int EnsureLayer(string name)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tm.FindProperty("layers");
        for (int i = 8; i < 32; i++)
            if (layers.GetArrayElementAtIndex(i).stringValue == name) return i;
        for (int i = 8; i < 32; i++)
        {
            var p = layers.GetArrayElementAtIndex(i);
            if (!string.IsNullOrEmpty(p.stringValue)) continue;
            p.stringValue = name;
            tm.ApplyModifiedProperties();
            return i;
        }
        Debug.LogWarning("[남겨진편지] 빈 레이어가 없어 Walls 레이어를 못 만들었습니다.");
        return 0;
    }
}
