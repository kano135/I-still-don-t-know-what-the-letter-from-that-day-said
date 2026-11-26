"""GPT가 크게 그린 4x4 달리기 시트(흰 배경)를 걷기와 같은 32x48 칸 16개로 만든다.
흰 배경은 가장자리에서 이어진 흰색만 지운다(붕대 같은 안쪽 흰색은 남김).
사용: cut_run.py <원본> <출력폴더> <이름> <기준키(걷기 몸 높이, 47)>
"""
import sys, pathlib
from collections import deque
from PIL import Image

src, out, name, body_h = sys.argv[1], pathlib.Path(sys.argv[2]), sys.argv[3], int(sys.argv[4])
im = Image.open(src).convert("RGBA")
W, H = im.size
px = im.load()

def whiteish(c): return c[3] < 20 or (c[0] > 225 and c[1] > 225 and c[2] > 225)
# 가장자리에서 흰색 flood fill → 투명
seen = bytearray(W * H); q = deque()
for x in range(W): q.extend([(x, 0), (x, H - 1)])
for y in range(H): q.extend([(0, y), (W - 1, y)])
while q:
    x, y = q.popleft()
    i = y * W + x
    if seen[i] or not whiteish(px[x, y]): continue
    seen[i] = 1; px[x, y] = (0, 0, 0, 0)
    if x > 0: q.append((x - 1, y))
    if x < W - 1: q.append((x + 1, y))
    if y > 0: q.append((x, y - 1))
    if y < H - 1: q.append((x, y + 1))

def dust(c): return c[0] > 200 and c[1] > 185 and c[2] > 140 and c[0] - c[2] > 25   # 베이지 먼지 덩어리

def bands(occ, n_want):
    """채워진 구간 찾기 (빈 줄로 나뉜 덩어리). 가장 큰 n_want 개."""
    runs, start = [], None
    for i, v in enumerate(occ + [0]):
        if v and start is None: start = i
        if not v and start is not None: runs.append((start, i)); start = None
    runs = sorted(sorted(runs, key=lambda r: r[1] - r[0], reverse=True)[:n_want])
    assert len(runs) == n_want, runs
    return runs

alpha = im.getchannel("A")
row_occ = [1 if alpha.crop((0, y, W, y + 1)).getbbox() else 0 for y in range(H)]
rows = bands(row_occ, 4)
cells = []
for (y0, y1) in rows:
    strip = alpha.crop((0, y0, W, y1))
    col_occ = [1 if strip.crop((x, 0, x + 1, y1 - y0)).getbbox() else 0 for x in range(W)]
    # 먼지가 따로 떨어진 덩어리를 만들 수 있으니 넓은 4개만
    cols = bands(col_occ, 4) if sum(1 for _ in col_occ) else []
    cells.append([(x0, y0, x1, y1) for (x0, x1) in cols])

def body_box(box):
    x0, y0, x1, y1 = box
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            c = px[x, y]
            if c[3] > 128 and not dust(c): xs.append(x); ys.append(y)
    return min(xs), min(ys), max(xs) + 1, max(ys) + 1

# 크기 기준: 첫 줄 첫 칸(서 있는 모습)의 몸 높이 = 걷기 몸 높이
b = body_box(cells[0][0])
scale = body_h / (b[3] - b[1])
out.mkdir(parents=True, exist_ok=True)
DIRS = ["down", "up", "left", "right"]
for r, row in enumerate(cells):
    for c, box in enumerate(row):
        bx0, by0, bx1, by1 = body_box(box)
        piece = im.crop(box)
        sw, sh = max(1, round(piece.width * scale)), max(1, round(piece.height * scale))
        small = piece.resize((sw, sh), Image.NEAREST)
        a = small.getchannel("A").point(lambda v: 255 if v > 128 else 0); small.putalpha(a)
        # 몸 가운데를 칸 가운데, 몸 아래(발)를 칸 바닥에
        cx = ((bx0 + bx1) / 2 - box[0]) * scale
        foot = (by1 - box[1]) * scale
        cell = Image.new("RGBA", (32, 48), (0, 0, 0, 0))
        cell.alpha_composite(small, (round(16 - cx), round(48 - foot))) if 0 else cell.paste(small, (round(16 - cx), round(48 - foot)), small)
        cell.save(out / f"{name}_{DIRS[r]}_{c}.png")
print("scale", round(scale, 4), "rows", [len(r) for r in cells])
