using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// 새 스토리(v2) 1장 「이름」 간단판. 대본: 개인게임/스토리_v2/04_정리본v2_프롤로그부터_1장보스까지.txt
// 11_Chapter1 대기 병동 3층 → 12_WaitingRoom 끝없는 대기실(첫 보스). 지도: 개인게임/도구/maps_ch1.py
// shortcut: 이름 팔찌(목숨)·잿벌레가 기록을 먹는 시간 제한은 아직 없음 (하트·스위치로 대신). 정식판에서 넣는다.
public static partial class StageBuilder
{
    const string WaitingScene = "12_WaitingRoom";
    static readonly Dictionary<char, GameObject> bugs = new Dictionary<char, GameObject>(), records = new Dictionary<char, GameObject>(),
        switches = new Dictionary<char, GameObject>();

    static Spec Chapter1() => new Spec
    {
        Name = Chapter1Scene, Music = "병원", Next = WaitingScene,
        Dark = 0.2f, LightOn = 0.55f,
        Map = MapCh1,
        Intro = L("(긴 복도. 흩어진 서류, 쓰러진 링거대. 형광등 하나가 꺼졌다 켜졌다.)", "…아무도 없어요?"),
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'n':
                    Again(Inspect("안내판", pos, Furniture, "DECAL_벽_0", true,
                        "「대기 병동 3F · 면회 사절 · 이름을 잃은 분은 1층 대기실로」",
                        "대기 병동…? 이름을 잃은 분…?", "…무슨 소리야."), "「이름을 잃은 분은 1층 대기실로」");
                    return true;

                // 기록 조각: 처음엔 잿벌레가 덮고 있음 → 그 방 스위치를 켜면 흩어지고 읽힌다
                case 'a': Record(c, pos, "기록 조각 1", "나    이 : 20세\n입원 경과 : ■■■ 이후 장기 입원 중",
                              L("스무 살.", "…그것도 몰랐네, 나.")); return true;
                case 'b': Record(c, pos, "기록 조각 2", "진 단 명 : 확장성 심근병증\n소    견 : 심장 기능 지속 저하. 이식 외 근본 치료 방법 없음.",
                              L("(손이 저절로 가슴의 거즈로 간다.)", "심장….", "그래서 여기가 당기는 거구나.")); return true;
                case 'c': Record(c, pos, "기록 조각 3", "입 원 력 : 12세 첫 입원. 이후 입·퇴원 반복.\n최근 3년 : 퇴원 기록 없음.",
                              L("열두 살부터….", "3년 동안… 한 번도 밖에 못 나갔다고?")); return true;
                case 'd': Record(c, pos, "기록 조각 4", "생년월일 : ○○○○년 {생일월}월 {생일일}일",
                              L("{생일월}월 {생일일}일.", "…내 생일.", "그 달력 동그라미… 내 생일이었구나.", "…누가 그려 준 거지.")); return true;
                case 'q': case 'w': case 'e': case 'f':
                {
                    var it = Inspect("전등 스위치 " + c, pos, new Color(0.9f, 0.9f, 0.5f), c == 'f' ? "OBJ_스위치" : "OBJ_스위치", true,
                        c == 'f' ? "(비상등 줄을 당겼다. 희미한 불이 들어온다.)" : "(찰칵. 불이 들어왔다.)", "(검은 재 같은 벌레들이 사락사락 흩어진다.)");
                    it.onlyOnce = true; it.linesAfterUsed = L("불은 켜져 있다."); it.sound = "스위치";
                    switches[c] = it.gameObject;
                    // 불을 켜면 근처 귀신이 모인다
                    var lure = it.gameObject.AddComponent<LightLure>();
                    lure.radius = 18f;
                    if (c == 'q')
                    {
                        // 첫 스위치: 문틈의 가슴 뚫린 귀신이 손짓으로 경고 → 그다음 귀신이 온다
                        var glimpse = Obj("문틈의 누군가", CellPos(12, 7), new Color(0.7f, 0.75f, 0.85f), "CHAR_남자_walk_down_0", 5, objects);
                        glimpse.SetActive(false);
                        var warn = Script("오빠의 첫 경고",
                            "(복도 쪽 어둠, 문틈 너머에 누군가 서 있다. 키가 크고, 가슴이 뚫려 있다.)",
                            "(손짓: 천장의 불을 가리킨다. 고개를 천천히 젓는다.)",
                            "(손짓: 손을 귀에 댔다가, 복도 저쪽 끝을 가리킨다.)",
                            "(손짓: 사물함을 가리킨다.)",
                            "…불 켜지 말라는 거야?", "저쪽에서… 뭐가 온다고?",
                            "(끼익— 끼익— 복도 저쪽에서 바퀴 소리.)", "(돌아보니 문틈의 누군가는 없다.)",
                            "[불을 켜면 근처 귀신이 모인다. 숨을 곳을 먼저 봐 둘 것.]");
                        Show(it.onInteract, glimpse);
                        On(it.onInteract, warn.Play);
                        Hide(warn.onFinished, glimpse);
                        On(warn.onFinished, lure.Lure);
                    }
                    else On(it.onInteract, lure.Lure);
                    return true;
                }

                case 'H':
                {
                    // 302호 할아버지: 침대에 누워 있다가, 장면 뒤 링거 귀신이 되어 일어난다
                    named["할아버지 침대"] = Inspect("할아버지", pos, Furniture, "PROP_병실_0", true,
                        "잠든 할아버지. 손목 팔찌에 이름이 또렷하다. 「김■■ 님」", "…숨은 쉬는 것 같은데.").gameObject;
                    var ghost = MakeGuard(pos + Vector2.right, cur.Map.Length - 1 - Mathf.FloorToInt(pos.y), Mathf.FloorToInt(pos.x) + 1, true, false);
                    ghost.SetActive(false);
                    named["할아버지 귀신"] = ghost;
                    return true;
                }
                case 'T':
                {
                    var st = Talk("귀신이 되는 사람", pos, 2.2f,
                        "(커튼 너머 침대에 할아버지가 누워 있다. 손목 팔찌에 이름이 또렷하다.)", "…사람이다. 사람이 있어.", "할아버지…? 저기요….",
                        "(깨지 않는다.)", "(침대 발치의 진료 기록에 잿벌레가 새카맣게 몰려든다.)",
                        "(아주 멀리서, 이 꿈이 아닌 어딘가의 소리.)", "「…사망 시각… 오후 열한 시 사십 분….」", "(화륵— 종이가 타는 소리.)",
                        "(기록이 까맣게 말려 들어가고, 팔찌의 이름이 한 글자씩 사라진다.)", "(마지막 글자가 지워진다.)",
                        "(할아버지가 천천히 일어난다. 고개가 이상한 각도로 꺾인다. 링거대를 붙잡고, 끌기 시작한다.)",
                        "……", "…저거… 사람이었어.", "(내 손목 팔찌를 내려다본다. 이름 끝 획이 아주 조금, 흐려져 있다.)", "…나도.", "…나도 먹히고 있는 거야?");
                    named["할아버지 장면"] = st.gameObject;
                    return true;
                }

                case 'W':
                    Again(Inspect("화이트보드", pos, Color.white, "PROP_간호사실_12", true,
                        "환자 배치표. 거의 다 하얗게 비었다.", "1인실 칸에만 꾹꾹 눌러 쓴 글씨.",
                        "「(닉네임) — 보호자 매일 방문 (밤 11시 이후). 면회 시간 지나도 허락해 줄 것.」", "…매일? 밤 11시 넘어서… 누가."),
                        "「보호자 매일 방문 (밤 11시 이후)」");
                    return true;
                case 'M':
                    Again(Inspect("수간호사 메모", pos, Color.white, "PROP_간호사실_10", true,
                        "책상 위 메모. 반듯한 글씨.", "「여기 환자들은 아직 아무 데도 가지 않았다.」",
                        "「기록이 전부 지워진 환자는 깨어나지 않음. 이름을 계속 불러 줄 것.」",
                        "이름을… 계속 불러 줄 것.", "…누가, 나를 불러 주고 있었던 거야?"),
                        "「이름을 계속 불러 줄 것.」");
                    return true;
                case 'K':
                {
                    var it = Inspect("서랍", pos, Furniture, "PROP_간호사실_14", true, "(맨 아래 서랍에 열쇠 꾸러미. 꼬리표: 「처치실」)");
                    it.giveItem = "처치실 열쇠"; it.onlyOnce = true; it.linesAfterUsed = L("빈 서랍."); it.sound = "아이템";
                    return true;
                }
                case 'Y':
                    LockedDoor(pos, "처치실 열쇠", L("「처치실」. 잠겨 있다.", "(열쇠 구멍이 있다.)"), "(철컥. 처치실 문이 열렸다.)");
                    return true;
                case 'X':
                {
                    var go = Obj("기록 보관함", pos, new Color(0.4f, 0.42f, 0.45f), "PROP_처치실_14", 0, objects);
                    go.AddComponent<BoxCollider2D>();
                    Trigger(go, 1.8f);
                    var lk = go.AddComponent<PasswordLock>();
                    lk.useBirthday = true;
                    lk.linesBefore = L("철제 기록 보관함. 네 자리 번호 자물쇠.", "(자물쇠 옆에 매직으로: 「비번 = 환자 생일」)", "환자 생일….");
                    lk.linesAgain = L("(번호 자물쇠. 네 자리. 「비번 = 환자 생일」)");
                    lk.linesWrong = L("(철컥. 안 열린다.)");
                    lk.hintLines = L("…내 생일. 어디서 봤더라. 샤워실….");
                    lk.linesRight = L("(딸깍.)", "(보관함 안쪽만 잿벌레가 닿지 않았다. 누가 문틈을 테이프로 꼼꼼히 막아 두었다.)");
                    named["보관함"] = go;
                    return true;
                }
                case 'j':
                {
                    var l = MakeLetter("일기 1", pos, "PROP_간호사실_9", "일기 — 12살",
                        "입원 3일째.\n\n오늘도 주사를 세 번 맞았다.\n■■가 끝나면 아이스크림 사 준다고 했는데\n■■는 밤에 왔다. 아이스크림은 녹아 있었다.\n손에서 시멘트 냄새가 났다.\n\n그래도 녹은 거 같이 먹었다. 맛있었다.\n■■ 손은 차가웠는데 이상하게 따뜻했다.");
                    l.linesAfterReading = new[] { "■■….", "…누구야. 왜 이 부분만 안 보여.", "…시멘트 냄새. 그 점퍼." };
                    l.gameObject.SetActive(false);
                    named["일기1"] = l.gameObject;
                    return true;
                }
                case 'k':
                {
                    var l = MakeLetter("간호 기록", pos, "PROP_간호사실_9", "간호 기록",
                        "이식 대기 등록 — 대기번호 {대기번호}\n보호자 상담: 인공심장 비용 안내함.\n보호자 반응: ■■■■■■■■");
                    l.linesAfterReading = new[] { "대기번호….", "나… 심장을 기다리고 있었구나.", "(그 순간, 복도 형광등이 한꺼번에 꺼진다.)" };
                    l.gameObject.SetActive(false);
                    named["간호기록"] = l.gameObject;
                    return true;
                }
                case 'Z':
                {
                    var man = Obj("가슴 뚫린 귀신", pos, new Color(0.7f, 0.75f, 0.85f), "CHAR_남자_walk_down_0", 5, objects);
                    man.SetActive(false);
                    var st = Talk("가슴 뚫린 귀신을 만남", pos + Vector2.left * 1.5f, 3f,
                        "(깜깜한 복도. 무너진 벽 앞에만 희미한 빛. 그 빛 속에 누군가 서 있다.)",
                        "(키가 크다. 낡은 점퍼. 고개를 숙여 얼굴이 머리카락에 가려 있다.)",
                        "(가슴 한가운데가 뻥 뚫려 있다. 구멍 너머로 뒤의 벽이 보인다.)", "(손목에 팔찌가 없다.)", "……!",
                        "(알아들을 수 없는 소리)", "…뭐…라고?", "(같은 소리. 조금 더 급하게. 손을 들어 내 뒤를 가리킨다.)", "뒤…?",
                        "(돌아보는 순간, 바닥과 벽의 검은 재가 일어나 수십 개의 손이 된다.)", "(발목을 잡아당긴다. 바닥이 물처럼 꺼진다—)");
                    st.gameObject.SetActive(false);
                    var exit = st.gameObject.AddComponent<SceneExit>();
                    exit.sceneName = cur.Next;
                    On(st.onFinished, exit.Go);
                    named["오빠 첫 등장"] = man;
                    named["오빠 첫 등장 대사"] = st.gameObject;
                    return true;
                }
            }
            return false;
        },
        After = () =>
        {
            foreach (var kv in new[] { ('q', 'a'), ('w', 'b'), ('e', 'c'), ('f', 'd') })
            {
                var sw = switches[kv.Item1].GetComponent<Interactable>();
                Hide(sw.onInteract, bugs[kv.Item2]);
                Show(sw.onInteract, records[kv.Item2]);
            }
            bugs.Clear(); records.Clear(); switches.Clear();

            var scene = named["할아버지 장면"].GetComponent<StoryTrigger>();
            Hide(scene.onFinished, named["할아버지 침대"]);
            Show(scene.onFinished, named["할아버지 귀신"]);

            var lk = named["보관함"].GetComponent<PasswordLock>();
            Show(lk.onUnlocked, named["일기1"]);
            Show(lk.onUnlocked, named["간호기록"]);

            // 간호 기록을 읽으면 불이 꺼지고, 복도 끝에 가슴 뚫린 귀신
            var nurse = named["간호기록"].GetComponent<Letter>();
            var dark = new GameObject("불 꺼짐").AddComponent<LightSwitch>();
            dark.globalLight = globalLight;
            dark.onIntensity = 0.06f;
            On(nurse.onRead, dark.TurnOn);
            Show(nurse.onRead, named["오빠 첫 등장"]);
            Show(nurse.onRead, named["오빠 첫 등장 대사"]);
            AddDreamFX();
        },
    };

    static void Record(char c, Vector2 pos, string title, string body, string[] after)
    {
        var l = MakeLetter(title, pos, "PROP_간호사실_9", title, body);
        l.linesAfterReading = after;
        l.gameObject.SetActive(false);
        records[c] = l.gameObject;
        bugs[c] = Inspect("잿벌레", pos, new Color(0.1f, 0.1f, 0.1f), "DECAL_바닥_5", false,
            "(검은 재가 뭉친 벌레 떼가 종이를 갉아먹고 있다.)", "(갉아먹힌 자리가 불에 탄 것처럼 까맣게 말려 들어간다.)",
            "…글씨를 먹고 있어.", "…불을 켜면 흩어질까.").gameObject;
    }

    // ═════════════ 12 끝없는 대기실 · 첫 보스 ═════════════
    static Spec WaitingRoom() => new Spec
    {
        Name = WaitingScene, Music = "병원", Next = "13_Chapter2",
        Dark = 0.3f, LightOn = 0.3f,
        Map = MapWait,
        Intro = L("(끝이 안 보이는 대기실. 의자마다 고개를 푹 숙인 사람들. 모두 손목에 하얀 팔찌.)",
            "(띵동.)", "「{대기번호 - 2}번 환자분.」", "(앞줄 사람 하나가 일어나 창구로 간다. 종이 팔이 그를 끌어당긴다. 화륵—)",
            "(띵동.)", "「{대기번호 - 1}번 환자분.」",
            "(내 손에 언제부터인지 번호표가 쥐어져 있다. {대기번호})", "…다음이 나야.",
            "(띵동.)", "「{대기번호}번. {대기번호}번 환자분.」",
            "(창구가 찢어지듯 열리고, 번호표와 타다 남은 기록지로 엉긴 것이 일어선다. 종이 팔이 허리를 감는다.)",
            "싫어… 싫어, 놔!", "(—쾅!)", "(누군가 몸으로 부딪쳐 온다. 종이 팔이 찢겨 나간다.)",
            "(가슴 뚫린 귀신. 어깨가 들썩인다.)", "(알아들을 수 없는 소리)", "(손을 내민다. 손바닥에 하얀 시멘트 가루.)",
            "……", "(손짓: 전광판을 가리키고, 대기실 세 곳의 스위치 상자를 차례로 가리킨다.)", "저걸… 꺼야 한다는 거야?",
            "[Space] 귀신 옆에서 손을 잡는다/놓는다. 잡고 있으면 귀신들이 못 본다. 대신 천천히 걷고, 아래 온기 게이지가 줄어든다.",
            "온기가 다 떨어지면 손이 풀린다. 놓고 숨어 있으면 다시 찬다. 뛰면 손이 풀린다."),
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'B':
                    named["오빠"] = Obj("가슴 뚫린 귀신", pos, new Color(0.7f, 0.75f, 0.85f), "CHAR_남자_walk_down_0", 5, objects);
                    return true;
                case '1': case '2': case '3':
                    named["전광판" + c] = Obj("전광판", pos, Color.white, "PROP_로비_4", 2, objects);
                    return true;
                case 'O':
                    named["보스"] = MakeGuard(pos, cur.Map.Length - 1 - Mathf.FloorToInt(pos.y), Mathf.FloorToInt(pos.x), false, true);
                    return true;
                case 'x':
                {
                    var it = Inspect("전원 스위치 x", pos, new Color(0.6f, 0.6f, 0.55f), "PROP_검사실_13", true,
                        "(철컥.)", "(전광판 한 칸이 꺼졌다.)", "(창구 쪽에서 비명 같은 소리. 타다 남은 종이가 흩날린다.)");
                    it.giveItem = "전원1"; it.onlyOnce = true; it.linesAfterUsed = L("꺼져 있다."); it.sound = "스위치";
                    named["스위치x"] = it.gameObject;
                    return true;
                }
                case 'y':
                {
                    var it = Inspect("전원 스위치 y", pos, new Color(0.6f, 0.6f, 0.55f), "PROP_검사실_13", true,
                        "(철컥.)", "(전광판 두 번째 칸이 꺼졌다.)",
                        "(창구 안의 것이 몸을 다 꺼낸다. 종이 팔이 대기실을 휩쓴다.)",
                        "(가슴 뚫린 귀신이 내 등을 창구 쪽으로 떠민다.)", "(손짓: 가.)",
                        "(그리고 돌아서서, 그것을 향해 몸을 던진다.)",
                        "(거대한 종이 팔이 그를 후려친다. 의자 줄을 부수며 어둠 속으로 날아간다.)", "아…!", "……", "(이제 혼자다.)");
                    it.requiredItem = "전원1";
                    it.linesWithoutItem = L("전원 스위치.", "(…가리킨 순서가 있었다. 왼쪽부터.)");
                    it.giveItem = "전원2"; it.onlyOnce = true; it.linesAfterUsed = L("꺼져 있다."); it.sound = "스위치";
                    named["스위치y"] = it.gameObject;
                    return true;
                }
                case 'z':
                {
                    var it = Inspect("전원 스위치 z", pos, new Color(0.6f, 0.6f, 0.55f), "PROP_검사실_13", true,
                        "(철컥.)", "(전광판이 퍽 꺼진다. 「띵—」 소리가 늘어지다 멈춘다.)",
                        "(번호표와 기록지로 엉긴 몸이 재와 종이비처럼 쏟아진다.)",
                        "(의자의 사람들이 고개를 든다. 그리고 하나씩, 연기처럼 흩어진다. 아무도 끌려가지 않고.)",
                        "(발밑에 번호표 한 장.)", "「대기번호 {대기번호} · 등록 장기: 심장 · 호출: ■■■■년 ■월 ■일」",
                        "호출 날짜….", "…나, 불렸던 거야? 심장이… 왔던 거야?",
                        "(무너진 의자 더미에서, 가슴 뚫린 귀신이 천천히 몸을 일으킨다. 모습이 조금 흐려져 있다.)",
                        "…괜찮아?", "(고개를 아주 살짝 끄덕인다. 그리고 바닥을 가리킨다.)",
                        "(바닥이 물처럼 꺼진다. 이번에는 아프지 않다. 누가 뒤에서 받쳐 주는 것처럼.)",
                        "(3층 복도. 무너진 벽이 비켜나 있고, 아래층 계단이 보인다. 귀신은 없다.)",
                        "…저 사람이 손 잡아 줬을 때, 이름이 다시 진해졌어.", "(손바닥에 하얀 가루.)", "…시멘트.",
                        "(일기를 다시 펼친다.)", "「■■ 손은 차가웠는데 이상하게 따뜻했다.」",
                        "……", "아까 그 손.", "…차가웠는데.", "너… 누구야.", "— 1장 「이름」 끝 —");
                    it.requiredItem = "전원2";
                    it.linesWithoutItem = L("창구 옆 전원 스위치.", "(…다른 두 개를 먼저 꺼야 할 것 같다.)");
                    it.onlyOnce = true; it.linesAfterUsed = L("꺼져 있다."); it.sound = "스위치";
                    var exit = it.gameObject.AddComponent<SceneExit>();
                    exit.sceneName = cur.Next;
                    exit.linesIfMissing = new[] { "(2장 「보호자」는 아직 만들지 않았어요.)" };
                    On(it.onInteract, exit.Go);
                    named["스위치z"] = it.gameObject;
                    return true;
                }
            }
            return false;
        },
        After = () =>
        {
            var hold = player.AddComponent<HandHold>();
            hold.companion = named["오빠"].transform;
            Hide(named["스위치x"].GetComponent<Interactable>().onInteract, named["전광판1"]);
            var y = named["스위치y"].GetComponent<Interactable>();
            Hide(y.onInteract, named["전광판2"]);
            Hide(y.onInteract, named["오빠"]);
            var z = named["스위치z"].GetComponent<Interactable>();
            Hide(z.onInteract, named["전광판3"]);
            Hide(z.onInteract, named["보스"]);
            AddDreamFX();
        },
    };

    static readonly string[] MapCh1 =
    {
            "                                                                ",
            "              #############                                     ",
            "  #############...........#                                     ",
            "  #..........##.=...=...=.#  #############                      ",
            "  #.=.=.=.=..##...........####...........#                      ",
            "  #..........##.............##.?..+++..+.#                      ",
            "  #..........##.H...b....w..##...........#                      ",
            "  #.a......q.##.............##...........#                      ",
            "  #..........##...........~.##.c.....G..e#                      ",
            "  #.!..L..%..##...........####...........#                      ",
            "  #..........##.....T.....#  #.@........L#                      ",
            "  #####.############.######  #####.#######                      ",
            " ######.############.#############.#######                      ",
            " #..........................L............#                      ",
            " #P..n..................G................#                      ",
            " #........L..............................#                      ",
            " #....................................C..#                      ",
            " #####.##############.##############....##                      ",
            "  ####.###### #######.#######      #....# ##############        ",
            "  #.........# #.............#      #....# #............#        ",
            "  #.d...f...# #.W....M....&.#      #....# #.^...X....!.#        ",
            "  #.........# #.............#      #....# #.....j.k....#        ",
            "  #.........# #.+..K....+...#      #....# #............#        ",
            "  #.....L...# #.............#      #....########Y###########    ",
            "  #.........# #.$$.......L..#      #.......................#    ",
            "  #.~.......# #.............#      #....................Z.C#    ",
            "  #.........# ###############      #.......................#    ",
            "  ###########                      #########################    ",
            "                                                                ",
            "                                                                "
    };
    static readonly string[] MapWait =
    {
            "                                                            ",
            " ########################################################## ",
            " #.........................123............................# ",
            " #..........................O.............................# ",
            " #....................$$$$...z...$$$$.....................# ",
            " #........................................................# ",
            " #....++++++++..++++++++..........++++++++..++++++++......# ",
            " #........................................................# ",
            " #........................##...##.................G.......# ",
            " #........................##...##.........................# ",
            " #....++++++++..++++++++..........++++++++..++++++++......# ",
            " #........................................................# ",
            " #.x....................................G...............y.# ",
            " #........................................................# ",
            " #....++++++++..++++++++..........++++++++..++++++++......# ",
            " #........................................................# ",
            " #..........G.............................................# ",
            " #........................................................# ",
            " #....++++++++..++++++++..........++++++++..++++++++......# ",
            " #........................................................# ",
            " #........................##...##.........................# ",
            " #........................##...##.........................# ",
            " #....++++++++..++++++++..........++++++++..++++++++......# ",
            " #........................................................# ",
            " #.............G..........................................# ",
            " #..........................P.B...........................# ",
            " #.C....................................................C.# ",
            " #........................................................# ",
            " ########################################################## ",
            "                                                            "
    };
}
