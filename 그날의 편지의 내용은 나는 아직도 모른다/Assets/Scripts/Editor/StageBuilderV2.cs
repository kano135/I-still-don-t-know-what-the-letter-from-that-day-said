using UnityEngine;

// 새 스토리(v2). 대본: 개인게임/스토리_v2/
// 0. 프롤로그 「잠긴 방」 — 꿈속 폐병원 3층 끝 1인실. 이름 하나를 알고, 숨겨진 망치로 문을 부수고 나간다.
// 이름은 아직 안 정해서 제목 화면에서 입력한 이름((닉네임))을 쓴다.
public static partial class StageBuilder
{
    const string PrologueScene = "10_Prologue";
    const string Chapter1Scene = "11_Chapter1";

    static Spec Prologue() => new Spec
    {
        Name = PrologueScene, Music = "병원", Next = Chapter1Scene,
        Dark = 0.22f, LightOn = 0.5f,
        // b 침대  c 의자·점퍼  w 창문  k 달력  r 거울  p 서류 더미(뒤에 망치)  D 잠긴 문  E 다음 장
        Map = new[]
        {
            "###############",
            "#..w.....k#...#",
            "#b........#.r.#",
            "#c............#",
            "#.........#...#",
            "#.....P...#####",
            "#p........#    ",
            "####D######    ",
            "   #.#         ",
            "   #E#         ",
            "   ###         ",
        },
        Intro = new[]
        {
            "…쿵.", "……쿵.", "(소리가 조금 어긋나 있다. 하나가 뛰고, 아주 늦게 또 하나가 따라 뛰는 것처럼.)",
            "…여기… 어디지.", "(몸을 일으킨다. 환자복. 가슴께가 조금 당긴다.)", "…윽.",
            "나… 왜 여기 있지.", "…나… 누구지?",
            "(손목에 플라스틱 환자 팔찌. 글씨가 전부 번져서 읽을 수 없다.)", "…이름이 있었을 텐데.",
        },
        Custom = (c, pos) =>
        {
            switch (c)
            {
                case 'b':
                    Again(Inspect("침대", pos, Furniture, "PROP_병실_0", true,
                        "시트가 반만 흐트러져 있다. 내가 누워 있던 자리만 움푹하다.",
                        "(머리맡 쪽에 의자가 바짝 붙어 있다. 누가 오래 앉아 있었던 것처럼.)"),
                        "아직 조금 따뜻하다.");
                    return true;
                case 'c':
                    Again(Inspect("의자", pos, Furniture, "PROP_병실_8", true,
                        "등받이에 낡은 작업복 점퍼가 걸려 있다. 내 것치고는 너무 크다.",
                        "주머니에 먼지 묻은 목장갑 한 짝.", "…누구 거지."),
                        "점퍼에서 시멘트 냄새가 난다.");
                    return true;
                case 'w':
                    Again(Inspect("창문", pos, Furniture, "TILE2_3층_병동_벽_r1c0", true,
                        "바깥이 하나도 안 보인다.", "새까만 게 아니라, 아무것도… 없다."),
                        "(창에 손을 대자 차갑다. 유리 너머에서 누가 똑같이 손을 댄 자국이 있다.)");
                    return true;
                case 'k':
                    Again(Inspect("달력", pos, Furniture, "OBJ_달력", true,
                        "숫자가 전부 지워진 달력.", "칸 하나에만 빨간 동그라미 자국이 남아 있다. 동그라미 안의 글씨는 긁혀 나갔다.",
                        "…무슨 날이었지."),
                        "빨간 동그라미. …무슨 날이었지.");
                    return true;
                case 'r':
                    Again(Inspect("거울", pos, Furniture, "DECAL_벽_14", true,
                        "금 간 거울. 창백한 얼굴. 낯설다.", "…이게 나야?",
                        "(환자복 깃 사이로, 가슴 한가운데 길게 붙은 거즈가 보인다.)", "…수술… 한 건가."),
                        "거울 속 내가 나보다 조금 늦게 눈을 깜빡인 것 같았다.", "…기분 탓이겠지.");
                    return true;
                case 'p':
                {
                    var hammer = Inspect("망치", pos, new Color(0.55f, 0.4f, 0.25f), "망치", false,
                        "서류를 치우자, 벽과 서류 사이에 망치가 숨겨져 있다.",
                        "손잡이에 테이프가 감겨 있다. 손이 덜 아프게 누가 일부러 감아 둔 것처럼.",
                        "…왜 이런 데 망치가.", "…누가 숨겨 둔 거지? 날 가둔 사람이…? 아니면….");
                    hammer.giveItem = "망치";
                    hammer.sound = "아이템";
                    Hide(hammer.onInteract, hammer.gameObject);
                    hammer.gameObject.SetActive(false);

                    var pile = MakeLetter("서류 더미", pos, "PROP_간호사실_9", "진 료 기 록 지",
                        "환 자 명 : (닉네임)\n" +
                        "생년월일 : ■■■■■■■■\n" +
                        "진 단 명 : ■■■■■■■■■\n" +
                        "보 호 자 : ■■■  (관계: ■■)\n" +
                        "비    고 : ■■■■■■■■■■■■■■■■■■■");
                    pile.linesBeforeReading = L("바닥에 쌓인 병원 서류. 진료 기록, 검사지, 무슨 동의서…",
                        "전부 글씨가 검게 번져서 읽을 수 없다.", "…다 지워져 있어.", "(맨 위 한 장을 집어 든다.)");
                    pile.linesAfterReading = L("……(닉네임).", "…이게… 내 이름이야?",
                        "(소리 내어 불러 본다. 낯선데, 이상하게 목에 걸리지 않는다.)",
                        "…(닉네임). …응. 맞는 것 같아.",
                        "(아주 멀리서 누군가 그 이름을 부르는 소리. 금방 사라진다.)",
                        "(서류 더미를 옆으로 치웠다.)");
                    Show(pile.onRead, hammer.gameObject);
                    return true;
                }
                case 'D':
                {
                    var door = Inspect("잠긴 문", pos, Furniture, "OBJ_문", true,
                        "…부숴도 되는 거겠지.", "쾅.", "쾅.", "쾅—!",
                        "(쇠막대가 튕겨 나가며 문이 열린다. 차가운 바람.)",
                        "(문 너머, 어두운 복도. 멀리 형광등 하나가 깜빡인다.)",
                        "……", "…일단, 나가 보자.", "내가 누군지… 여기 어딘가에 적혀 있을지도 몰라.");
                    door.gameObject.layer = wallLayer;
                    door.requiredItem = "망치";
                    door.linesWithoutItem = L("손잡이를 돌려도 꿈쩍하지 않는다. 밖에서 무언가 걸려 있다.",
                        "(문틈으로 보니 쇠막대 같은 게 손잡이에 끼워져 있다.)", "…밖에서 잠근 거야?", "누가… 날 가둔 거지.",
                        "…손으로는 안 돼. 뭔가 단단한 게 있으면….");
                    door.sound = "문열림";
                    Hide(door.onInteract, door.gameObject);
                    return true;
                }
            }
            return false;
        },
        After = AddDreamFX,
    };

    // 처음 조사 뒤부터 나오는 짧은 대사 ("다시 조사")
    static void Again(Interactable it, params string[] lines)
    {
        it.onlyOnce = true;
        it.linesAfterUsed = lines;
    }
}
