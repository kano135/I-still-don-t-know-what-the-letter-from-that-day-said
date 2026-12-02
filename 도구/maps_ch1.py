"""새 스토리 1장 지도 2장: 대기 병동 3층(11_Chapter1), 끝없는 대기실(12_WaitingRoom).
바닥을 파내면 둘레에 벽이 자동으로 생긴다. 검사: 한 번만 나와야 할 글자, P에서 걸어서 닿는지, 잠긴 문 없이는 못 가는지.
사용: python maps_ch1.py <출력폴더>  → map_ch1.txt, map_wait.txt (C# 배열 줄)
"""
import sys, pathlib
from collections import deque

class Floor:
    def __init__(s, h, w): s.h, s.w = h, w; s.g = [[" "] * w for _ in range(h)]
    def carve(s, r0, c0, r1, c1):
        for r in range(r0, r1 + 1):
            for c in range(c0, c1 + 1):
                if s.g[r][c] == " ": s.g[r][c] = "."
    def put(s, r, c, ch): s.g[r][c] = ch
    def puts(s, r, c, t):
        for i, ch in enumerate(t):
            if ch != " ": s.put(r, c + i, ch)
    def rows(s):
        out = [row[:] for row in s.g]
        for r in range(s.h):
            for c in range(s.w):
                if s.g[r][c] == " " and any(0 <= r + a < s.h and 0 <= c + b < s.w and s.g[r + a][c + b] != " "
                                            for a in (-1, 0, 1) for b in (-1, 0, 1)):
                    out[r][c] = "#"
        return ["".join(x) for x in out]

SOLID = set("#|([)]$^!&=%?+@L ")

def reach(rows, block=""):
    H, W = len(rows), len(rows[0])
    st = next((r, c) for r in range(H) for c in range(W) if rows[r][c] == "P")
    seen = {st}; q = deque([st])
    while q:
        r, c = q.popleft()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (r + a, c + b)
            if 0 <= n[0] < H and 0 <= n[1] < W and n not in seen and rows[n[0]][n[1]] not in SOLID and rows[n[0]][n[1]] not in block:
                seen.add(n); q.append(n)
    got = set()
    for r, c in seen:
        for a, b in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
            if 0 <= r + a < H and 0 <= c + b < W: got.add(rows[r + a][c + b])
    return got

def check(rows, once, gates=()):
    assert len({len(r) for r in rows}) == 1
    for ch in once:
        n = sum(r.count(ch) for r in rows); assert n == 1, (ch, n)
    got = reach(rows)
    miss = [ch for ch in once if ch not in got]; assert not miss, ("닿을 수 없음", miss)
    for door, behind in gates:
        leak = [ch for ch in behind if ch in reach(rows, door)]; assert not leak, ("문 없이 닿음", door, leak)

# ── 11_Chapter1: 대기 병동 3층 ──
# P 시작 · n 안내판 · a~d 기록 조각(잿벌레) · q w e f 각 방 전등 스위치 · T 302호 할아버지 장면 · H 할아버지(나중에 귀신)
# W 화이트보드 · M 수간호사 메모 · K 서랍(처치실 열쇠) · Y 처치실 문 · X 기록 보관함(생일 비번) · j 일기 1 · k 간호 기록
# Z 가슴 뚫린 귀신(보관함 뒤 나타남) · G 링거 귀신 · L 사물함 · C 저장
f = Floor(30, 64)
f.carve(13, 2, 16, 40)                                    # 긴 복도
f.carve(17, 36, 26, 39); f.carve(24, 40, 26, 58)          # ㄱ자로 꺾여 무너진 벽 쪽
f.carve(3, 3, 10, 12); f.carve(11, 7, 12, 7)              # 301호
f.carve(2, 15, 10, 25); f.carve(5, 26, 8, 27); f.carve(11, 20, 12, 20)   # 302호 (튀어나온 구석)
f.carve(4, 30, 10, 40); f.carve(11, 34, 12, 34)           # 휴게실
f.carve(19, 3, 26, 11); f.carve(17, 6, 18, 6)             # 샤워실
f.carve(19, 15, 25, 27); f.carve(17, 21, 18, 21)          # 간호사실
f.carve(19, 43, 22, 54); f.carve(23, 48, 23, 48)          # 처치실 (문 Y)
f.put(23, 48, "Y")
f.puts(14, 2, "P..n")
f.puts(15, 10, "L"); f.puts(13, 28, "L"); f.puts(16, 38, "C")
f.put(14, 24, "G")
# 301
f.puts(4, 4, "=.=.=.=")
f.puts(7, 4, "a......q")
f.puts(9, 4, "!..L..%")
# 302 (할아버지)
f.puts(3, 16, "=...=...=")
f.puts(6, 16, "H...b....w")
f.put(10, 20, "T")
f.puts(8, 26, "~")
# 휴게실 (링거 귀신 하나 더)
f.puts(5, 31, "?..+++..+")
f.puts(8, 31, "c.....G..e")
f.puts(10, 31, "@........L")
# 샤워실
f.puts(20, 4, "d...f")
f.puts(23, 4, "....L")
f.puts(25, 4, "~.......")
# 간호사실
f.puts(20, 16, "W....M....&")
f.puts(22, 16, "+..K....+..")
f.puts(24, 16, "$$.......L.")
# 처치실
f.puts(20, 44, "^...X....!")
f.puts(21, 44, "....j.k...")
# 무너진 벽 앞 (가슴 뚫린 귀신)
f.puts(25, 52, "....Z.C")
ch1 = f.rows()
check(ch1, "PnabcdqwefTHWMKYXjkZ", gates=[("Y", "Xjk")])

# ── 12_WaitingRoom: 끝없는 대기실 ──
# P 시작 · B 가슴 뚫린 귀신 · x y z 전원 스위치(왼쪽 기둥·오른쪽 기둥·창구 옆) · O 창구 안의 것(보스) · 1 2 3 전광판 칸
# + 의자 줄 · G 고개 숙인 사람들(돌아다님) · C 저장
w = Floor(30, 60)
w.carve(2, 2, 27, 57)
for r in (6, 10, 14, 18, 22):                              # 의자 줄 (사이사이 통로)
    for c0 in (6, 16, 34, 44):
        w.puts(r, c0, "++++++++")
for r, c in ((8, 26), (8, 31), (20, 26), (20, 31)):        # 기둥
    w.g[r][c] = " "; w.g[r][c + 1] = " "; w.g[r + 1][c] = " "; w.g[r + 1][c + 1] = " "
w.puts(2, 27, "123")
w.puts(3, 26, "..O..")
w.puts(4, 22, "$$$$...z...$$$$")
w.puts(25, 28, "P.B")
w.put(12, 3, "x"); w.put(12, 56, "y")
w.put(16, 12, "G"); w.put(12, 40, "G"); w.put(24, 15, "G"); w.put(8, 50, "G")
w.put(26, 3, "C"); w.put(26, 56, "C")
wait = w.rows()
check(wait, "PBxyzO123")

out = pathlib.Path(sys.argv[1])
for name, rows in (("ch1", ch1), ("wait", wait)):
    (out / f"map_{name}.txt").write_text(",\n".join('            "' + r + '"' for r in rows), encoding="utf-8")
    print(name, len(rows), "x", len(rows[0])); print("\n".join(rows))
