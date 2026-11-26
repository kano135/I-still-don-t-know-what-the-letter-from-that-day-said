using System.Collections.Generic;
using UnityEngine;

// 장면의 글자 지도. 경비원이 벽을 돌아 길을 찾고(BFS), 다시 나타날 자리를 고를 때 쓴다.
// 칸 (행 r, 열 c) 의 가운데 = (c + 0.5, rows.Length - 1 - r + 0.5).
public class MapGrid : MonoBehaviour
{
    public static MapGrid Instance { get; private set; }
    public string[] rows;
    public string blocked = "#DERL 0";   // 경비원이 못 지나가는 글자 (장식 가구도 빌더가 여기 더함)

    void Awake() => Instance = this;

    public Vector2Int Cell(Vector2 p) => new Vector2Int(Mathf.FloorToInt(p.x), rows.Length - 1 - Mathf.FloorToInt(p.y));
    public Vector2 Center(Vector2Int c) => new Vector2(c.x + 0.5f, rows.Length - 1 - c.y + 0.5f);

    public bool Walkable(Vector2Int c) =>
        c.y >= 0 && c.y < rows.Length && c.x >= 0 && c.x < rows[c.y].Length && blocked.IndexOf(rows[c.y][c.x]) < 0;

    static readonly Vector2Int[] Dirs = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

    // from 에서 to 로 가는 길의 다음 칸 가운데. 길이 없으면 to 그대로.
    public Vector2 NextStep(Vector2 from, Vector2 to, int maxNodes = 4000)
    {
        Vector2Int s = Cell(from), t = Cell(to);
        if (s == t || !Walkable(t)) return to;
        var prev = new Dictionary<Vector2Int, Vector2Int> { [s] = s };
        var q = new Queue<Vector2Int>();
        q.Enqueue(s);
        while (q.Count > 0 && prev.Count < maxNodes)
        {
            var c = q.Dequeue();
            if (c == t) break;
            foreach (var d in Dirs)
            {
                var n = c + d;
                if (prev.ContainsKey(n) || !Walkable(n)) continue;
                prev[n] = c;
                q.Enqueue(n);
            }
        }
        if (!prev.ContainsKey(t)) return to;
        var step = t;
        while (prev[step] != s) step = prev[step];
        return Center(step);
    }

    // 걸을 수 있는 칸 가운데, avoid 에서 minDist 넘게 떨어진 곳 하나 (없으면 null)
    public Vector2? RandomFarCell(Vector2 avoid, float minDist)
    {
        var cand = new List<Vector2>();
        for (int r = 0; r < rows.Length; r++)
            for (int c = 0; c < rows[r].Length; c++)
            {
                var cell = new Vector2Int(c, r);
                if (rows[r][c] != '.' || !Walkable(cell)) continue;
                var p = Center(cell);
                if (Vector2.Distance(p, avoid) > minDist) cand.Add(p);
            }
        return cand.Count == 0 ? (Vector2?)null : cand[Random.Range(0, cand.Count)];
    }
}
