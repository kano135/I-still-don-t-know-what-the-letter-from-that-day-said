"""꿈속 폐병원 3층·2층·1층 지도. 바닥을 파내면(carve) 둘레에 벽이 저절로 생긴다 → 네모가 아닌 모양.
글자: # 벽(자동)  . 바닥  (빈칸) 아무것도 없음  O 무너진 바닥 구멍  나머지는 StageBuilder 주석 참고.
"""
import sys, pathlib
from collections import deque

SOLID = set("#|([)]$^!&=%?+@{};:/`LtwfpgoxiyTFUJHlMKuzeIjWRQqn ")   # 걸어서 못 지나가는 것 (빈칸 포함)

class Floor:
    def __init__(self, h, w):
        self.h, self.w = h, w
        self.g = [[" "] * w for _ in range(h)]
    def carve(self, r0, c0, r1, c1):                 # 양끝 포함
        for r in range(r0, r1 + 1):
            for c in range(c0, c1 + 1):
                if self.g[r][c] == " ": self.g[r][c] = "."
    def diag(self, r0, c0, steps, dr, dc, width=3):  # 계단식 비스듬한 통로
        for i in range(steps):
            r, c = r0 + i * dr, c0 + i * dc
            self.carve(min(r, r + dr * 0), c, r + width - 1, c + width - 1)
    def put(self, r, c, ch):
        if self.g[r][c] == " " and ch != ".": print("  (바닥 넓힘)", r, c, ch)
        self.g[r][c] = ch
    def puts(self, r, c, s):
        for i, ch in enumerate(s):
            if ch != " ": self.put(r, c + i, ch)
    def walls(self):
        out = [row[:] for row in self.g]
        for r in range(self.h):
            for c in range(self.w):
                if self.g[r][c] != " ": continue
                if any(0 <= r + dr < self.h and 0 <= c + dc < self.w and self.g[r + dr][c + dc] != " "
                       for dr in (-1, 0, 1) for dc in (-1, 0, 1)):
                    out[r][c] = "#"
        return ["".join(row) for row in out]

def reach(rows, extra_solid=""):
    H, W = len(rows), len(rows[0])
    start = next((r, c) for r in range(H) for c in range(W) if rows[r][c] == "P")
    seen = {start}; q = deque([start])
    while q:
        r, c = q.popleft()
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < H and 0 <= nc < W and (nr, nc) not in seen and rows[nr][nc] not in SOLID and rows[nr][nc] not in extra_solid:
                seen.add((nr, nc)); q.append((nr, nc))
    found = set()
    for (r, c) in seen:
        for dr, dc in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
            if 0 <= r + dr < H and 0 <= c + dc < W: found.add(rows[r + dr][c + dc])
    return found

def gate(rows, door, hidden):
    got = reach(rows.copy(), door)
    leak = [ch for ch in hidden if ch in got]
    assert not leak, ("문을 안 열어도 닿음", door, leak)

def check(rows, once, exits):
    H, W = len(rows), len(rows[0])
    assert all(len(r) == W for r in rows)
    for ch in once:
        n = sum(r.count(ch) for r in rows)
        assert n == 1, ("한 번만 있어야 함", ch, n)
    start = next((r, c) for r in range(H) for c in range(W) if rows[r][c] == "P")
    seen = {start}; q = deque([start])
    while q:
        r, c = q.popleft()
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < H and 0 <= nc < W and (nr, nc) not in seen and (rows[nr][nc] not in SOLID or rows[nr][nc] in exits):
                seen.add((nr, nc)); q.append((nr, nc))
    for r in range(H):
        for c in range(W):
            ch = rows[r][c]
            if ch in "#. O" or not (ch.isalnum()): continue
            assert any((r + dr, c + dc) in seen for dr, dc in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))), ("닿을 수 없음", ch, r, c)

# ───────────── 3층 · 무너진 병동 ─────────────
f = Floor(32, 70)
f.carve(2, 2, 9, 13); f.carve(4, 14, 7, 15); f.carve(1, 4, 1, 9)            # 어두운 방 (튀어나온 구석)
f.carve(10, 7, 10, 7)                                                      # 비밀번호 문 자리
f.carve(11, 6, 22, 9); f.carve(15, 4, 18, 5)                               # 서쪽 세로 복도 (옆으로 불룩)
f.carve(23, 3, 28, 11); f.carve(26, 12, 27, 13)                            # 비상계단 방
f.carve(12, 10, 14, 47)                                                    # 위 복도
f.carve(3, 21, 9, 33); f.carve(5, 34, 8, 36); f.carve(2, 24, 2, 30)        # 301호 (모서리 깎인 방)
f.carve(10, 27, 11, 27)                                                    # 301호 입구
f.carve(3, 40, 8, 50); f.carve(9, 44, 11, 45)                              # 간호사실
f.carve(16, 13, 21, 23); f.carve(18, 24, 20, 25); f.carve(15, 17, 15, 17)  # 처치실 + 문 자리
f.carve(11, 37, 11, 37)                                                    # 307호 문 자리
f.diag(14, 30, 7, 1, 1)                                                    # 무너진 벽 사이 비스듬한 길
f.carve(20, 36, 23, 58)                                                    # 아래 복도
f.carve(15, 55, 25, 67); f.carve(14, 59, 14, 64)                           # 엘리베이터 홀
f.carve(24, 40, 27, 46)                                                    # 아래 복도 남쪽 창고
# 어두운 방 (원래 물건 그대로)
f.puts(1, 4, "p.w..y")
f.puts(2, 2, "|...........[")
f.puts(3, 2, "(.....t.....]")
f.puts(4, 2, ").f........g...")
f.puts(5, 2, "....d.........")
f.puts(6, 2, ".s......x.....")
f.puts(7, 2, ".........c....")
f.puts(8, 2, "..P..k......]")
f.put(10, 7, "D")
# 서쪽 복도 · 비상계단
f.puts(11, 6, "C...")
f.puts(16, 4, "L.")
f.puts(20, 6, "~..O")
f.puts(23, 3, "$$......!")
f.puts(25, 3, "U........")
f.puts(27, 3, "^...A....")
# 위 복도
f.puts(12, 10, "....................m.1.........+.......L....")
f.puts(13, 10, "...L......~.........................h.......")
f.puts(14, 10, "..........................O.....!..........")
f.put(11, 37, "o")
f.put(15, 17, "T")
# 301호
f.puts(2, 24, "=.=.=.=")
f.puts(4, 21, "=...=...=...=")
f.puts(5, 21, ".....K........")
f.puts(7, 21, "=...=.......=...")
f.puts(8, 21, "!.......L....")
# 간호사실
f.puts(3, 40, "?..W.....$$")
f.puts(5, 40, "++.....++..")
f.puts(7, 40, "&.........L")
# 처치실
f.puts(16, 13, "$$...!...&$")
f.puts(18, 13, "^..B......^")
f.puts(20, 13, "~.....a....")
# 비스듬한 길 · 아래 복도 · 창고
f.puts(17, 33, "O")
f.puts(20, 36, "C.........G.........L..")
f.puts(22, 36, "......O..........~.....")
f.puts(24, 40, "$.$.$..")
f.puts(26, 40, "L.....$")
# 엘리베이터 홀
f.puts(14, 59, "J...F.")
f.puts(17, 55, "+.+.+.....&..")
f.puts(21, 55, "......2......")
f.puts(24, 55, "@...........L")
rows3 = f.walls()
check(rows3, "pwfdtgsyxcPkDBmhoaKWTFUJ12", set("DTU0"))
gate(rows3, "D", "BamhKWTFUJ")
gate(rows3, "T", "Ba")

# ───────────── 2층 · ㅁ자 검사층 ─────────────
f = Floor(34, 70)
f.carve(14, 2, 18, 7); f.carve(15, 8, 17, 10)                              # 계단 도착
f.carve(8, 10, 10, 60); f.carve(24, 10, 26, 60)                            # ㅁ자 위·아래
f.carve(8, 10, 26, 12); f.carve(8, 58, 26, 60)                             # ㅁ자 왼·오른
f.carve(11, 34, 12, 35); f.carve(13, 22, 21, 46); f.carve(15, 47, 19, 49)  # 수술실 (가운데)
f.carve(1, 17, 7, 23); f.carve(2, 14, 6, 26)                               # 소아병동 (둥근 방)
f.carve(1, 40, 6, 56); f.carve(7, 48, 7, 48)                               # 기록실 (선반 미로)
f.carve(27, 16, 27, 16); f.carve(28, 12, 31, 20)                           # 차단기실
f.carve(27, 50, 27, 50); f.carve(28, 44, 32, 56); f.carve(30, 57, 31, 59)  # 원장실
f.carve(19, 13, 22, 18)                                                    # 접수대
f.carve(15, 61, 19, 66)                                                    # 엘리베이터
f.puts(16, 3, "P..")
f.puts(14, 2, "$$..!")
f.puts(18, 2, "C...L")
# 수술실
f.puts(13, 22, "!..^...^...^...!..$..^...")
f.puts(16, 26, "=......A......=")
f.puts(19, 22, "&...........&.....L......")
f.put(10, 30, "N")
# 소아병동
f.puts(2, 15, "Q...........")
f.puts(4, 14, "@.........R..")
f.puts(6, 15, "=.=.=.=.=.=")
f.put(7, 20, "."); f.carve(7, 20, 7, 20)
f.put(3, 23, "1")
# 기록실 미로 (e = 처음 선반, j = 돌아오면 바뀐 선반)
f.puts(1, 40, ".e.e.e.e.e.e.e.e.")
f.puts(2, 40, ".e...e...j...e.b.")
f.puts(3, 40, ".e.j.e.e.j.e.e...")
f.puts(4, 40, ".....j...e...j.e.")
f.puts(5, 40, ".e.e.e.j.e.e...e.")
# 차단기실 · 원장실 · 접수대
f.puts(28, 12, "H....$$..")
f.puts(30, 12, "L........")
f.put(27, 50, "l")
f.puts(28, 44, "$$......M....")
f.puts(30, 44, "+...+.......")
f.puts(32, 44, "......b2.....".replace("b", ".").replace("2", "."))
f.puts(20, 13, "I....")
f.puts(21, 13, "+.+..")
f.puts(17, 61, ".....J".replace("J", "."))
f.put(17, 66, "J")
# 경비원 귀신 둘 (엇갈려 순찰)
f.put(9, 40, "G"); f.put(18, 59, "V"); f.put(25, 30, "G")
f.puts(24, 20, "L"); f.puts(10, 50, "L"); f.puts(26, 45, "L")
f.put(9, 13, "C"); f.put(25, 57, "C")
f.puts(26, 34, "~")
rows2 = f.walls()
check(rows2, "PNQR1bHlMIJ", set("l"))
gate(rows2, "l", "M")

# ───────────── 1층 · 넓은 로비 ─────────────
f = Floor(30, 72)
f.carve(2, 2, 6, 9)                                                        # 엘리베이터 도착
f.carve(7, 4, 10, 20)
f.carve(11, 16, 19, 20); f.carve(5, 26, 8, 44); f.carve(8, 20, 22, 50)    # 계단식 로비
f.carve(14, 2, 26, 15); f.carve(23, 16, 25, 19)                            # 응급실
f.carve(3, 48, 9, 60); f.carve(10, 52, 11, 54)                             # 접수
f.carve(21, 51, 27, 66); f.carve(19, 51, 20, 53)                           # 대기실
f.carve(13, 51, 16, 65)                                                    # 정문 복도
f.carve(13, 67, 16, 70)                                                    # 정문 밖
f.puts(3, 3, "J.P...")
f.puts(5, 3, "C.....")
# 로비 (기둥 '$', 의자 줄 '+')
f.puts(9, 22, "$.......$.......$.......$")
f.puts(12, 24, "+++.+++...+++.+++.A")
f.puts(15, 22, "$.......$..G....$.......$")
f.puts(18, 24, "+++.+++...+++.+++..")
f.puts(21, 22, "$.......$.......$..W....$")
f.puts(6, 28, "@.......L.......@")
f.put(10, 30, "V")
# 응급실 커튼 골목 (침대·링거로 좁은 길)
f.puts(14, 2, "q.......u....")
f.puts(16, 2, "=.!.=.!.=.!.=")
f.puts(18, 2, ".............")
f.puts(20, 2, "=.!.=.!.=.!.=")
f.puts(22, 2, "L......C.....")
f.puts(24, 2, "=.!.=.!.=.!.=")
# 접수
f.puts(3, 48, "$$...z....$$")
f.puts(5, 48, "+++++++....")
f.puts(8, 48, "L..........")
# 대기실
f.puts(21, 51, "?.....e.......?.")
f.puts(23, 51, "+++.+++.+++.+++.")
f.puts(25, 51, "+++.+++.+++.+++.")
f.puts(27, 51, "...L......@.....")
# 정문
f.puts(13, 51, "C.............n")
f.puts(14, 66, "K")
f.puts(13, 67, "..v..")
f.puts(15, 67, "..2..")
f.g[14][71] = "E"
rows1 = f.walls()
check(rows1, "PJquezKvn2E", set("KE"))
gate(rows1, "K", "vE")

out = pathlib.Path(sys.argv[1])
for name, rows in (("3f", rows3), ("2f", rows2), ("1f", rows1)):
    (out / f"map_{name}.txt").write_text(",\n".join('            "' + r + '"' for r in rows), encoding="utf-8")
    print(name, len(rows), "x", len(rows[0]))
    print("\n".join(rows))
