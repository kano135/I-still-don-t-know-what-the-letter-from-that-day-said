using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// 폐병원 층마다: 바닥 16종 섞기, 벽 앞면·깨진 창문·벽 윗면, 바닥 흔적·작은 가구 흩뿌리기, 창문 달빛.
// 그림: Assets/Art/Game/타일/TILE2_* (32 칸), Assets/Art/Game/폐병원/PROP_*·DECAL_*·LIGHT_* (칸 번호 0~15).
public static partial class StageBuilder
{
    class HospSet
    {
        public string floor, wall;
        public string[] props;   // 벽 아래에 흩뿌리는 작은 가구 (안 막힘)
    }

    static readonly Dictionary<string, HospSet> Hosp = new Dictionary<string, HospSet>
    {
        { "H3", new HospSet { floor = "TILE2_3층_병동_바닥", wall = "TILE2_3층_병동_벽", props = new[] {
            "PROP_병실_3", "PROP_병실_4", "PROP_병실_5", "PROP_병실_8", "PROP_병실_9", "PROP_병실_11", "PROP_병실_15",
            "PROP_간호사실_1", "PROP_간호사실_6", "PROP_간호사실_9", "PROP_간호사실_11", "PROP_간호사실_15",
            "PROP_처치실_4", "PROP_처치실_5", "PROP_처치실_8", "PROP_처치실_11" } } },
        { "H2", new HospSet { floor = "TILE2_2층_검사층_바닥", wall = "TILE2_2층_검사층_벽", props = new[] {
            "PROP_수술실_6", "PROP_수술실_7", "PROP_수술실_11", "PROP_수술실_12", "PROP_수술실_14", "PROP_수술실_15",
            "PROP_검사실_1", "PROP_검사실_6", "PROP_검사실_11", "PROP_검사실_12",
            "PROP_소아병동_9", "PROP_소아병동_10", "PROP_소아병동_11", "PROP_원장실_8", "PROP_원장실_9" } } },
        { "H1", new HospSet { floor = "TILE2_1층_로비_바닥", wall = "TILE2_1층_로비_벽", props = new[] {
            "PROP_로비_2", "PROP_로비_5", "PROP_로비_7", "PROP_로비_8", "PROP_로비_9", "PROP_로비_10",
            "PROP_응급실_2", "PROP_응급실_6", "PROP_응급실_7", "PROP_응급실_11", "PROP_응급실_12", "PROP_응급실_14", "PROP_응급실_15" } } },
    };

    static readonly Dictionary<string, Tile> hospTiles = new Dictionary<string, Tile>();

    static Tile HospTile(string sheet, int r, int c, Tile.ColliderType col)
    {
        string key = $"{sheet}_r{r}c{c}";
        if (hospTiles.TryGetValue(key, out var t)) return t;
        var sp = ArtLinker.TilePiece(sheet, r, c);
        return hospTiles[key] = sp ? ArtTile($"Assets/Art/Tiles/{key}.asset", sp, col) : null;
    }

    // 0~99 고정 난수 (같은 칸은 늘 같은 값)
    static int Roll(int row, int x, int salt) => Mathf.Abs((row * 73856093) ^ (x * 19349663) ^ (salt * 83492791)) % 100;

    static Tile HospFloor(HospSet s, int row, int x)
    {
        int roll = Roll(row, x, 1);
        int r = roll < 58 ? 0 : roll < 83 ? 1 : roll < 95 ? 2 : 3;   // 깨끗 > 금 > 웅덩이 > 잔해
        return HospTile(s.floor, r, Roll(row, x, 2) % 4, Tile.ColliderType.None) ?? floorTile;
    }

    static Tile HospWall(HospSet s, int row, int x, bool face)
    {
        if (!face) return HospTile(s.wall, 2, Roll(row, x, 3) % 4, Tile.ColliderType.Grid) ?? wallTile;
        // 앞면: 가끔 깨진 창문 (창문 아래엔 달빛)
        if (Roll(row, x, 4) < 13)
        {
            var win = HospTile(s.wall, 1, Roll(row, x, 5) % 2, Tile.ColliderType.Grid);
            if (win) { pendingLights.Add((CellPos(row + 1, x), "LIGHT_빛_0")); return win; }
        }
        return HospTile(s.wall, 0, Roll(row, x, 6) % 4, Tile.ColliderType.Grid) ?? wallTile;
    }

    static readonly List<(Vector2 pos, string art)> pendingLights = new List<(Vector2, string)>();

    // 바닥 빈칸에 부서진 흔적(14%)과, 벽 바로 아래 칸엔 작은 가구(18%). 둘 다 길을 막지 않는다.
    static void Clutter(int row, int x, Vector2 pos)
    {
        if (!Hosp.TryGetValue(SheetAt(row, x) ?? "", out var s)) return;
        bool underWall = row > 0 && x < cur.Map[row - 1].Length && cur.Map[row - 1][x] == '#';
        if (underWall && Roll(row, x, 7) < 18)
        {
            var art = s.props[Roll(row, x, 8) % s.props.Length];
            Obj("잡동사니", pos + new Vector2(0, 0.15f), Color.white, art, -1, objects);
            return;
        }
        if (Roll(row, x, 9) < 14)
            Obj("바닥 흔적", pos, Color.white, "DECAL_바닥_" + Roll(row, x, 10) % 16, -3, objects);
        else if (Roll(row, x, 11) < 3)
            pendingLights.Add((pos, "LIGHT_빛_1"));   // 꺼질 듯한 형광등 아래 초록빛
    }

    static void PlaceLights()
    {
        // ArtSlot 은 색을 흰색으로 되돌리므로, 빛은 그림을 바로 끼워 반투명을 지킨다
        foreach (var (pos, art) in pendingLights)
        {
            var sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Game/폐병원/{art}.png");
            if (!sp) continue;
            var go = new GameObject("빛");
            go.transform.SetParent(objects);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = -4;
            sr.color = new Color(1, 1, 1, 0.55f);
        }
        pendingLights.Clear();
    }
}
