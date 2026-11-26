using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

// 2장 꿈속 폐병원: 3층 → 2층 → 1층. 앞의 단서를 찾아야 다음 단서가 보인다.
// 지도는 maps_hospital.py 로 만든 것 (바닥을 파내면 둘레에 벽이 생겨 네모가 아님).
// 층마다 쓰는 글자 (Stage1 의 원래 글자 p w f d c y t g x s k D B m h o a b v 는 그대로 Stage1 Custom 이 처리):
//   O 무너진 바닥 구멍   A 다가가면 사라지는 그림자   J 엘리베이터   U 비상계단
//   3층: W 화이트보드  K 침대 밑 열쇠  T 처치실 문  F 우리 나무 그림 → 금고(0342)  a 편지2(+힌트)
//   2층: N 야광 글씨  Q 곰 인형  R 장난감 상자(퓨즈)  H 차단기  l 원장실 잠금  M 가족사진 → 금고(0307)  I 방문객 명부  e/j 바뀌는 선반
//   1층: q 응급실 칠판  u z e TV 순서 퍼즐  n 쪽지  K 정문 번호(1542)  W 틀리면 나오는 경비원 귀신
public static partial class StageBuilder
{
    static Spec Hospital3F()
    {
        var s = Stage1();
        var shared = s.Custom;
        var after = s.After;
        s.Map = Map3F;
        s.Next = "01b_Hospital_2F";
        s.TileAt = (r, c) => r <= 10 && c <= 16 ? "TILE_01_어두운방" : null;
        s.Custom = (c, pos) => Puzzles3F(c, pos) || Dream(c, pos) || shared(c, pos);
        s.After = () => { after?.Invoke(); Wire3F(); AddDreamFX(); };
        return s;
    }

    static Spec Hospital2F()
    {
        var s = Stage1();
        var shared = s.Custom;
        s.Name = "01b_Hospital_2F"; s.Next = "01c_Hospital_1F";
        s.Map = Map2F;
        s.Bleeding = false; s.Dark = 0.03f; s.LightOn = 0.5f;
        s.TileAt = null;
        s.Intro = L("(계단을 다 내려오자— 쾅!)", "(등 뒤에서 철문이 닫혔다.)", "…돌아갈 수 없어.", "2층. 전기가 나갔는지 아무것도 안 보인다.", "…어딘가에 전원이 있을 거야.");
        s.IntroChoice = null;
        s.Custom = (c, pos) => Puzzles2F(c, pos) || Dream(c, pos) || shared(c, pos);
        s.After = () => { Wire2F(); AddDreamFX(); };
        return s;
    }

    static Spec Hospital1F()
    {
        var s = Stage1();
        var shared = s.Custom;
        s.Name = "01c_Hospital_1F"; s.Next = "02_Stage2_Annex";
        s.Map = Map1F;
        s.Bleeding = false; s.Dark = 0.22f; s.LightOn = 0.5f;
        s.TileAt = null;
        s.Intro = L("(띵—)", "(엘리베이터 문이 열렸다. 1층.)", "로비 저쪽에 정문이 보인다.", "…저기로 나가면 돼.");
        s.IntroChoice = null;
        s.Custom = (c, pos) => Puzzles1F(c, pos) || Dream(c, pos) || shared(c, pos);
        s.After = () => { Wire1F(); AddDreamFX(); };
        return s;
    }

    // ───── 전 층 공통: 구멍 · 그림자 · 엘리베이터 · 비상계단 ─────
    static bool Dream(char c, Vector2 pos)
    {
        switch (c)
        {
            case 'O':
            {
                var go = Obj("무너진 바닥", pos, new Color(0.02f, 0.02f, 0.04f), "구멍", -2, objects);
                Trigger(go, 0.55f);
                go.AddComponent<Hole>();
                return true;
            }
            case 'A':
            {
                var go = Obj("그림자", pos, Color.black, "CHAR_어린동생_walk_up_0", 6, objects);
                go.AddComponent<Apparition>();
                return true;
            }
            case 'U':
            {
                var it = Inspect("비상계단", pos, Furniture, "OBJ_비상문", true, "(철컥— 자물쇠가 풀렸다.)", "(계단 아래는 깜깜하다.)", "…내려가자.");
                it.gameObject.layer = wallLayer;
                it.requiredItem = "비상계단 열쇠";
                it.linesWithoutItem = L("비상계단 문.", "(굵은 자물쇠가 걸려 있다. 열쇠가 필요하다.)");
                it.sound = "문열림";
                Exit(it);
                return true;
            }
            case 'J':
                if (cur.Name == "01b_Hospital_2F")
                {
                    var it = Inspect("엘리베이터", pos, Furniture, "PROP_검사실_15", true, "(삑.)", "(문이 열린다. 1층 버튼만 불이 들어와 있다.)");
                    it.requiredItem = "엘리베이터 카드";
                    it.linesWithoutItem = L("엘리베이터.", "(카드를 대는 곳이 있다. 카드가 없으면 움직이지 않는다.)");
                    it.sound = "문열림";
                    Exit(it);
                }
                else if (cur.Name == "01c_Hospital_1F")
                    Inspect("엘리베이터", pos, Furniture, "PROP_검사실_15", true, "(문이 닫혔다. 버튼을 눌러도 다시 열리지 않는다.)", "…돌아갈 곳은 없어.");
                else
                    Inspect("엘리베이터", pos, Furniture, "PROP_검사실_15", true, "엘리베이터. 버튼을 눌러도 반응이 없다.", "(문틈으로 차가운 바람이 새어 나온다.)");
                return true;
        }
        return false;
    }

    static void Exit(Interactable it)
    {
        var exit = it.gameObject.AddComponent<SceneExit>();
        exit.sceneName = cur.Next;
        On(it.onInteract, exit.Go);
    }

    static void AddDreamFX()
    {
        var fx = new GameObject("꿈 연출").AddComponent<DreamFX>();
        fx.globalLight = globalLight;
    }

    // 액자를 떼면 금고. 금고 번호를 맞히면 Reward.
    static (GameObject plain, GameObject removable, PasswordLock safe) FrameSafe(Vector2 pos, string frameArt, string[] plainLines,
        string password, string[] safeBefore, string[] hint, string rewardItem, string[] rewardLines)
    {
        var plain = Inspect("액자", pos, Furniture, frameArt, true, plainLines).gameObject;
        var removable = Inspect("떼어 볼 수 있는 액자", pos, Furniture, frameArt, true, "(액자를 벽에서 들어 올렸다.)", "…!", "벽 안에 작은 금고가 숨겨져 있다.").gameObject;
        removable.GetComponent<Interactable>().sound = "조사";
        removable.SetActive(false);

        var safeGo = Obj("금고", pos, new Color(0.35f, 0.37f, 0.4f), "PROP_처치실_14", 0, objects);
        safeGo.AddComponent<BoxCollider2D>();
        Trigger(safeGo, 1.8f);
        var safe = safeGo.AddComponent<PasswordLock>();
        safe.password = password;
        safe.linesBefore = safeBefore;
        safe.linesAgain = L("(번호 금고. 네 자리.)");
        safe.linesWrong = L("(삐빅— 열리지 않는다.)");
        safe.hintLines = hint;
        safe.linesRight = L("(딸깍.)", "(금고 문이 열렸다.)");
        safe.sound = "문열림";
        var reward = safeGo.AddComponent<Reward>();
        reward.item = rewardItem;
        reward.lines = rewardLines;
        On(safe.onUnlocked, reward.Give);
        Hide(reward.onGiven, safeGo);
        safeGo.SetActive(false);

        var rem = removable.GetComponent<Interactable>();
        Hide(rem.onInteract, removable);
        Show(rem.onInteract, safeGo);
        return (plain, removable, safe);
    }

    // ═════════════ 3층 · 무너진 병동 ═════════════
    static bool Puzzles3F(char c, Vector2 pos)
    {
        switch (c)
        {
            case 'W':
                named["화이트보드"] = Inspect("화이트보드", pos, Color.white, "PROP_간호사실_12", true,
                    "간호사실 화이트보드. 환자 배치표가 붙어 있다.", "(이름은 전부 번져서 읽을 수 없다.)",
                    "(그런데 301호 칸에만, 삐뚤빼뚤한 낙서.)", "「침대 밑!!」", "…침대 밑?").gameObject;
                return true;
            case 'K':
            {
                var it = Inspect("침대 밑", pos, ItemColor, "PROP_간호사실_13", false,
                    "(침대 밑을 더듬자 차가운 것이 손끝에 닿았다.)", "열쇠다. 꼬리표에 「처치실」.");
                it.giveItem = "처치실 열쇠";
                it.sound = "아이템";
                Hide(it.onInteract, it.gameObject);
                it.gameObject.SetActive(false);
                named["처치실 열쇠"] = it.gameObject;
                return true;
            }
            case 'T':
                LockedDoor(pos, "처치실 열쇠", L("「처치실」. 잠겨 있다.", "(열쇠 구멍이 있다.)"), "(철컥.)", "(처치실 문이 열렸다.)");
                return true;
            case 'a':
            {
                var l = MakeLetter("편지 2", pos, "편지", "편지 2",
                    "밥은 먹었어? …여긴 밥이 없구나.\n\n그럼 그냥 기억이라도 해.\n네가 끓여 준 라면. 계란 터뜨려서, 파 잔뜩.\n\n힘내. 조금만 더.\n\n추신. 계단 쪽은 무너졌어.\n엘리베이터 옆, 우리 나무 그림 뒤를 봐.");
                l.effect = LetterEffect.HealOne;
                l.linesBeforeReading = new[] { "편지가 떨어져 있다." };
                l.linesAfterReading = new[] { "…라면.", "(조금 힘이 났다.)", "…우리 나무 그림. 엘리베이터 옆." };
                named["편지2"] = l.gameObject;
                return true;
            }
            case 'F':
            {
                var fs = FrameSafe(pos, "PROP_처치실_15",
                    L("언덕 위 큰 나무 그림.", "(어두운 방에 걸려 있던 그림과 똑같다.)", "…왜 여기에도 있지."),
                    "0342", L("벽 속 금고. 번호 네 자리.", "…무슨 숫자지."),
                    L("(멈춘 시계가 떠오른다. 바늘이… 3시 42분.)"),
                    "비상계단 열쇠", L("(금고 안에 열쇠 하나와 접힌 쪽지.)", "열쇠 꼬리표: 「비상계단」", "쪽지: 「아래로. 조금만 더.」"));
                named["그림 그냥"] = fs.plain;
                named["그림 떼기"] = fs.removable;
                return true;
            }
        }
        return false;
    }

    static void Wire3F()
    {
        Show(named["화이트보드"].GetComponent<Interactable>().onInteract, named["처치실 열쇠"]);
        var letter = named["편지2"].GetComponent<Letter>();
        Hide(letter.onRead, named["그림 그냥"]);
        Show(letter.onRead, named["그림 떼기"]);
    }

    // ═════════════ 2층 · ㅁ자 검사층 ═════════════
    static readonly List<GameObject> shelvesA = new List<GameObject>(), shelvesB = new List<GameObject>();

    static bool Puzzles2F(char c, Vector2 pos)
    {
        switch (c)
        {
            case 'N':
            {
                var go = new GameObject("야광 글씨");
                go.transform.SetParent(objects);
                go.transform.position = pos + Vector2.up * 0.1f;
                var t = go.AddComponent<TextMeshPro>();
                t.text = "퓨즈는\n아이들 방";
                if (font) t.font = font;
                t.fontSize = 2.4f;
                t.alignment = TextAlignmentOptions.Center;
                t.color = new Color(0.55f, 1f, 0.7f, 0f);
                t.rectTransform.sizeDelta = new Vector2(4, 2);
                t.sortingOrder = 2;
                go.AddComponent<GlowWriting>().globalLight = globalLight;
                Talk("야광 글씨 대사", pos, 2f, "(바닥에 무언가 희미하게 빛나고 있다.)", "…글씨?", "「퓨즈는 아이들 방」");
                return true;
            }
            case 'Q':
            {
                var it = Inspect("곰 인형", pos, new Color(0.8f, 0.6f, 0.4f), "PROP_소아병동_4", true,
                    "(커다란 인형이 상자 위에 앉아 있다. 눈 하나가 떨어져 나갔다.)", "(인형을 옆으로 치웠다.)", "…그 밑에 장난감 상자.");
                Hide(it.onInteract, it.gameObject);
                named["곰 인형"] = it.gameObject;
                return true;
            }
            case 'R':
            {
                var it = Inspect("장난감 상자", pos, Furniture, "PROP_소아병동_2", true,
                    "(장난감 상자를 열었다.)", "(블록, 크레용, 머리끈… 그 사이에 퓨즈 하나.)", "…이걸로 전기를 살릴 수 있을까.");
                it.giveItem = "퓨즈";
                it.onlyOnce = true;
                it.linesAfterUsed = L("(빈 상자. 크레용 냄새가 난다.)");
                it.sound = "아이템";
                it.gameObject.SetActive(false);
                named["장난감 상자"] = it.gameObject;
                return true;
            }
            case 'H':
            {
                var it = Inspect("차단기", pos, new Color(0.5f, 0.5f, 0.45f), "PROP_검사실_13", true,
                    "(빈 칸에 퓨즈를 끼우고 레버를 올렸다.)", "(위잉— 형광등이 하나씩 깜빡이며 켜진다.)", "…밝아졌다. 그런데 이제 나도 잘 보이겠지.");
                it.requiredItem = "퓨즈";
                it.linesWithoutItem = L("차단기. 퓨즈 칸 하나가 비어 있다.");
                it.onlyOnce = true;
                it.linesAfterUsed = L("(레버가 올라가 있다.)");
                it.sound = "스위치";
                var sw = it.gameObject.AddComponent<LightSwitch>();
                sw.globalLight = globalLight;
                sw.onIntensity = cur.LightOn;
                On(it.onInteract, sw.TurnOn);
                named["차단기"] = it.gameObject;
                return true;
            }
            case 'l':
            {
                var it = Inspect("원장실 문", pos, Furniture, "OBJ_문", true, "「원장실」. 전자 잠금장치.", "(화면이 꺼져 있다. 전기가 없다.)");
                it.gameObject.layer = wallLayer;
                named["원장실 문"] = it.gameObject;
                return true;
            }
            case 'M':
            {
                var fs = FrameSafe(pos, "PROP_원장실_10", L("가족사진 액자."),
                    "0307", L("액자 뒤 금고. 번호 네 자리.", "…원장실에 왜 이런 게."),
                    L("(방문객 명부가 떠오른다. 매일, 같은 호실.)"),
                    "엘리베이터 카드", L("(금고 안에 카드 한 장.)", "「직원용 엘리베이터」", "(카드 뒷면에 볼펜 글씨: 「307호 보호자」)"));
                fs.plain.SetActive(false);      // 2층은 처음부터 떼어 볼 수 있음 (원장실 문이 관문)
                fs.removable.SetActive(true);
                return true;
            }
            case 'I':
                Inspect("방문객 명부", pos, Furniture, "PROP_로비_12", true,
                    "접수대 위 방문객 명부.", "(모든 줄이 같은 글씨다.)", "「307호」 「307호」 「307호」…", "…하루도 빠지지 않았다.");
                return true;
            case 'e':
            case 'j':
            {
                var go = Obj("선반", pos, Furniture, "OBJ_서류선반", 1, objects);
                go.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.9f);
                go.layer = wallLayer;
                (c == 'e' ? shelvesA : shelvesB).Add(go);
                if (c == 'j') go.SetActive(false);
                return true;
            }
        }
        return false;
    }

    static void Wire2F()
    {
        var bear = named["곰 인형"].GetComponent<Interactable>();
        Show(bear.onInteract, named["장난감 상자"]);
        var box = named["장난감 상자"].GetComponent<Interactable>();
        // 퓨즈를 찾으면 기록실 선반 배치가 바뀐다 (돌아가 보면 다른 방)
        foreach (var g in shelvesA) Hide(box.onInteract, g);
        foreach (var g in shelvesB) Show(box.onInteract, g);
        shelvesA.Clear(); shelvesB.Clear();
        Hide(named["차단기"].GetComponent<Interactable>().onInteract, named["원장실 문"]);
    }

    // ═════════════ 1층 · 넓은 로비 ═════════════
    static SequencePuzzle tvPuzzle;

    static bool Puzzles1F(char c, Vector2 pos)
    {
        switch (c)
        {
            case 'q':
                Inspect("응급실 칠판", pos, Color.white, "PROP_로비_13", true,
                    "응급실 칠판. 지워지다 만 낙서.", "「TV — ① 응급실 ② 접수 ③ 대기실. 순서대로!!」");
                return true;
            case 'u':
            case 'z':
            case 'e':
            {
                if (!tvPuzzle)
                {
                    tvPuzzle = new GameObject("TV 순서 퍼즐").AddComponent<SequencePuzzle>();
                    tvPuzzle.transform.SetParent(objects);
                    tvPuzzle.count = 3;
                }
                int index = c == 'u' ? 0 : c == 'z' ? 1 : 2;
                var go = Obj("TV", pos, new Color(0.2f, 0.2f, 0.25f), "PROP_로비_3", 0, objects);
                go.AddComponent<BoxCollider2D>();
                Trigger(go, 1.8f);
                var step = go.AddComponent<SequenceStep>();
                step.puzzle = tvPuzzle;
                step.index = index;
                return true;
            }
            case 'n':
                Inspect("쪽지", pos, Color.white, "PROP_로비_14", false, "(정문 옆에 붙은 쪽지.)", "「그 시간, TV가 말해 줄 거야.」");
                return true;
            case 'K':
            {
                var go = Obj("정문 셔터", pos, Furniture, "TILE2_1층_로비_벽_r1c3", 0, objects);
                go.layer = wallLayer;
                go.AddComponent<BoxCollider2D>();
                Trigger(go, 1.8f);
                var lk = go.AddComponent<PasswordLock>();
                lk.password = "1542";
                lk.linesBefore = L("정문 셔터. 번호판이 달려 있다. 네 자리.");
                lk.linesAgain = L("(정문 번호판. 네 자리.)");
                lk.linesWrong = L("(삐— 빨간 불.)", "(로비 어딘가에서 무언가 움직이는 소리가 났다.)");
                lk.hintLines = L("…TV. 뉴스가 몇 시라고 했지. 오후… 3시 42분.");
                lk.linesRight = L("(드르륵— 셔터가 올라간다.)", "(바깥 공기. 비 냄새.)");
                Hide(lk.onUnlocked, go);
                named["정문"] = go;
                return true;
            }
            case 'W':
            {
                var g = MakeGuard(pos, cur.Map.Length - 1 - Mathf.FloorToInt(pos.y), Mathf.FloorToInt(pos.x), false, false);
                g.SetActive(false);
                named["추가 경비원"] = g;
                return true;
            }
        }
        return false;
    }

    static void Wire1F()
    {
        var news = Script("뉴스",
            "(세 화면이 한꺼번에 켜졌다.)", "「…오늘 오후 3시 42분경… 시내 상가 앞 횡단보도에서…」",
            "「…트럭이… 보행자 두 명을… 두 명 모두 의식불…」", "(치직— 화면이 꺼졌다.)",
            "……", "…3시 42분. 오후니까… 15시 42분.");
        On(tvPuzzle.onSolved, news.Play);
        tvPuzzle = null;
        var lk = named["정문"].GetComponent<PasswordLock>();
        Show(lk.onWrong, named["추가 경비원"]);
    }

    // maps_hospital.py 결과 (손으로 고치면 파이썬 검사도 같이 고칠 것)
    static readonly string[] Map3F =
    {
            "   ########                                                           ",
            " ###p.w..y######       #########                                      ",
            " #|...........[#    ####=.=.=.=####    #############                  ",
            " #(.....t.....]###  #.............#    #?..W.....$$#                  ",
            " #).f........g...#  #=...=...=...=#### #...........#                  ",
            " #....d.........##  #.....K..........# #++.....++..#                  ",
            " #.s......x.....#   #................# #...........#                  ",
            " #.........c....#   #=...=.......=...# #&.........L#                  ",
            " #..P..k......]##   #!.......L.......# #...........#                  ",
            " #............##    #.............#### #####..######                  ",
            " ######D#######     #######.####### ###    #..#                       ",
            "     #C...#################.#########o######..##########              ",
            "     #........................m.1.........+.......L....#              ",
            "     #.......L......~.........................h.......##  ########    ",
            "   ###..............................O.....!..........######J...F.#### ",
            "   #......#######T############....#####################.............# ",
            "   #L.....# #$$...!...&$#    #.....##                 #.............# ",
            "   #......# #...........###  ##..O..##                #+.+.+.....&..# ",
            "   #......# #^..B......^..#   ##.....##               #.............# ",
            "   ###....# #.............#    ##.....#################.............# ",
            "     #~..O# #~.....a......#     ##..C.........G.........L...........# ",
            "     #....# #...........###      ##..........................2......# ",
            "  ####....###############         ##......O..........~..............# ",
            "  #$$......!#                      #................................# ",
            "  #.........#                      #####$.$.$..########@...........L# ",
            "  #U........###                        #.......#      #.............# ",
            "  #...........#                        #L.....$#      ############### ",
            "  #^...A......#                        #.......#                      ",
            "  #.........###                        #########                      ",
            "  ###########                                                         ",
            "                                                                      ",
            "                                                                      "
    };
    static readonly string[] Map2F =
    {
            "                #########              ###################            ",
            "             ####.......####           #.e.e.e.e.e.e.e.e.#            ",
            "             #.Q...........#           #.e...e...j...e.b.#            ",
            "             #.........1...#           #.e.j.e.e.j.e.e...#            ",
            "             #@.........R..#           #.....j...e...j.e.#            ",
            "             #.............#           #.e.e.e.j.e.e...e.#            ",
            "             #.=.=.=.=.=.=.#           #.................#            ",
            "         ########.......########################.#############        ",
            "         #...................................................#        ",
            "         #...C..........................G....................#        ",
            "         #....................N...................L..........#        ",
            "         #...#####################..######################...#        ",
            "         #...#       #############..############         #...#        ",
            " #########...#       #!..^...^...^...!..$..^...#         #...#        ",
            " #$$..!.##...#       #.........................####      #...#######  ",
            " #...........#       #............................#      #.........#  ",
            " #.P.........#       #....=......A......=.........#      #.........#  ",
            " #...........#       #............................#      #........J#  ",
            " #C...L.##...####### #............................#      #.V.......#  ",
            " #########.........# #&...........&.....L.........#      #.........#  ",
            "         #...I.....# #.........................####      #...#######  ",
            "         #...+.+...# #.........................#         #...#        ",
            "         #.........# ###########################         #...#        ",
            "         #...#############################################...#        ",
            "         #..........L........................................#        ",
            "         #....................G..........................C...#        ",
            "         #........................~..........L...............#        ",
            "         #######.#################################l###########        ",
            "           #H....$$..#                     #$$......M....#            ",
            "           #.........#                     #.............####         ",
            "           #L........#                     #+...+...........#         ",
            "           #.........#                     #................#         ",
            "           ###########                     #.............####         ",
            "                                           ###############            "
    };
    static readonly string[] Map1F =
    {
            "                                                                        ",
            " ##########                                                             ",
            " #........#                                    ###############          ",
            " #.J.P....#                                    #$$...z....$$.#          ",
            " #........#              ##################### #.............#          ",
            " #.C......#              #...................# #+++++++......#          ",
            " #........############   #..@.......L.......@# #.............#          ",
            " ###.................#####...................###.............#          ",
            "   #............................................L............#          ",
            "   #..................$.......$.......$.......$..............#          ",
            "   #..........................V....................#...#######          ",
            "   #############...................................#...#                ",
            "               #........+++.+++...+++.+++.A........#####################",
            " ###############...................................C.............n#..v..",
            " #q.......u.......................................................K....E",
            " #....................$.......$..G....$.......$...................#..2..",
            " #=.!.=.!.=.!.=...................................................#....#",
            " #.................................................#####################",
            " #......................+++.+++...+++.+++..........####                 ",
            " #....................................................#                 ",
            " #=.!.=.!.=.!.=.####..................................##############    ",
            " #..............#  #..$.......$.......$..W....$....?.....e.......?.#    ",
            " #L......C......####...............................................#    ",
            " #..................###############################+++.+++.+++.+++.#    ",
            " #=.!.=.!.=.!.=.....#                             #................#    ",
            " #..................#                             #+++.+++.+++.+++.#    ",
            " #..............#####                             #................#    ",
            " ################                                 #...L......@.....#    ",
            "                                                  ##################    ",
            "                                                                        "
    };
}
