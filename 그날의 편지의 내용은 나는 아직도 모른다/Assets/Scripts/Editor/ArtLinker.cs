using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Assets/Art/Game 에 넣은 도트 그림을 도트답게 불러오고(32 픽셀 = 1칸, 흐림 없음),
// 메뉴 "남겨진편지/그림 연결하기"로 GameArt.asset 칸에 끼운다.
public class ArtLinker : AssetPostprocessor
{
    const string Root = "Assets/Art/Game/";
    const string ArtPath = "Assets/Resources/GameArt.asset";

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Root)) return;
        var imp = (TextureImporter)assetImporter;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 32;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
    }

    // 게임 코드가 찾는 이름 → 그림 파일 이름
    static readonly (string code, string file)[] Items =
    {
        ("문", "OBJ_문"), ("열쇠", "UI_인벤토리아이콘_6"), ("편지", "OBJ_편지봉투"), ("쪽지", "OBJ_쪽지"),
        ("붕대", "OBJ_붕대"), ("사물함", "OBJ_사물함"), ("전등 스위치", "OBJ_스위치"), ("느낌표", "UI_느낌표_0"),
        ("핏자국", "OBJ_핏방울_1"), ("그림", "OBJ_그림"), ("소파", "OBJ_소파"), ("책상", "OBJ_책상"),
        ("안경", "OBJ_안경"), ("시체", "OBJ_시체"), ("떨어진 책", "OBJ_떨어진책"), ("나무", "OBJ_큰나무"),
        ("손전등", "OBJ_손전등"), ("침대", "OBJ_병원침대"), ("식탁", "OBJ_계란말이_미역국"), ("진열대", "OBJ_문방구진열대"),
        ("강아지 인형", "OBJ_강아지인형"), ("여자아이 옷", "OBJ_노란원피스"),
        ("하트", "UI_하트_0"), ("빈 하트", "UI_하트_2"), ("대화창", "UI_대화창"), ("편지지", "UI_편지지"),
        ("배터리", "UI_배터리_0"), ("제목 배경", "UI_제목배경"),
        ("회상1", "FB_회상1_넘어짐"), ("회상2", "FB_회상2_천둥밤"), ("회상3", "FB_회상3_왜곡된기억"), ("회상4", "FB_회상4_타임캡슐"),
        ("회상7", "END_A1_깨어난쪽"), ("회상8", "END_B1_남겨진쪽"),
    };

    static readonly (string code, string sheet)[] Characters =
    {
        ("주인공", "CHAR_주인공_walk"), ("동생", "CHAR_동생_walk"), ("길 안내하는 남자", "CHAR_남자_walk"),
        ("경비원", "CHAR_경비원_walk"), ("괴물", "CHAR_괴물_walk"),
    };

    [MenuItem("남겨진편지/그림 연결하기", priority = 1)]
    public static void Link()
    {
        AssetDatabase.Refresh();
        var all = AssetDatabase.FindAssets("t:Sprite", new[] { Root.TrimEnd('/') })
            .Select(AssetDatabase.GUIDToAssetPath)
            .ToDictionary(p => Path.GetFileNameWithoutExtension(p), p => AssetDatabase.LoadAssetAtPath<Sprite>(p));
        var art = AssetDatabase.LoadAssetAtPath<GameArt>(ArtPath);
        if (!art) { Debug.LogError("[남겨진편지] GameArt.asset 이 없습니다. 먼저 '모든 장면 만들기'를 누르세요."); return; }

        int missing = 0;
        foreach (var (code, sheet) in Characters)
        {
            var c = art.FindCharacter(code);
            if (c == null) art.characters.Add(c = new GameArt.Character { name = code });
            Sprite[] Frames(string dir) => Enumerable.Range(0, 4).Select(i => all.TryGetValue($"{sheet}_{dir}_{i}", out var s) ? s : null).ToArray();
            c.down = Frames("down"); c.up = Frames("up"); c.left = Frames("left"); c.right = Frames("right");
            // 뛰기 시트(<이름>_run)가 있으면 같이 끼운다
            var runSheet = sheet.Replace("_walk", "_run");
            Sprite[] Run(string dir) { var f = Enumerable.Range(0, 4).Select(i => all.TryGetValue($"{runSheet}_{dir}_{i}", out var s) ? s : null).ToArray(); return f.All(s => s) ? f : new Sprite[0]; }
            c.runDown = Run("down"); c.runUp = Run("up"); c.runLeft = Run("left"); c.runRight = Run("right");
            if (c.down.Any(s => s == null)) { missing++; Debug.LogWarning("[남겨진편지] 걷기 그림 없음: " + sheet); }
        }

        // 코드 이름으로 한 번, 파일 이름 그대로 한 번 (나중에 새 물건에서 파일 이름으로 바로 찾을 수 있게)
        void Put(string name, Sprite s)
        {
            var it = art.items.Find(i => i.name == name);
            if (it == null) art.items.Add(it = new GameArt.Item { name = name });
            it.sprite = s;
        }
        foreach (var (code, file) in Items)
        {
            if (all.TryGetValue(file, out var s)) Put(code, s);
            else { missing++; Debug.LogWarning("[남겨진편지] 그림 없음: " + file); }
        }
        foreach (var kv in all) Put(kv.Key, kv.Value);

        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
        Debug.Log($"[남겨진편지] 그림 연결 완료: 그림 {all.Count}장, 빠진 것 {missing}개");
    }

    // 장면 바닥/벽 타일용: 타일 시트의 (행, 열) 조각
    public static Sprite TilePiece(string sheet, int row, int col)
    {
        var path = $"{Root}타일/{sheet}_r{row}c{col}.png";
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
