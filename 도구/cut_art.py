"""받은 그림을 칸마다 잘라 Unity Assets/Art/Game/<폴더>/ 에 넣는다.
걷기 시트(4방향x4프레임)는 <이름>_down_0 … _right_3, 띠·격자는 <이름>_<번호>, 타일은 <이름>_r<행>c<열>.
"""
import re, shutil, sys, pathlib
from PIL import Image

src, dst = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
DIRS = ["down", "up", "left", "right"]

def cell_of(stem, w, h):
    """(셀 너비, 셀 높이, 종류) — 종류: walk / grid / tile / single"""
    if stem.startswith("TILE_"): return 32, 32, "tile"
    if stem.endswith("_ref") or stem.startswith(("FB_", "END_", "CH_", "INT_", "FACE_")): return w, h, "single"
    if re.search(r"_(walk|walk_\w+|chase)$", stem):
        return 32, h // 4, "walk"
    table = {
        "CHAR_괴물_flinch": (32, 64), "CHAR_괴물_search": (32, 64), "CHAR_남자_umbrella": (32, 56),
        "CHAR_어린남매_handhold": (64, 40), "CHAR_부모님_사진용": (48, 48),
        "UI_하트": (16, 16), "UI_배터리": (32, 16), "UI_느낌표": (16, 16), "UI_선택지": (160, 24),
        "UI_인벤토리칸": (24, 24), "UI_인벤토리아이콘": (16, 16), "UI_비효과": (64, 64),
        "OBJ_촛불": (16, 32), "OBJ_신호등": (16, 48), "OBJ_셔터": (64, 32), "OBJ_벽시계_움직임": (32, 32), "OBJ_핏방울": (8, 8),
    }
    if stem in table: return (*table[stem], "grid")
    if stem.startswith("CHAR_") and h == 48 and w > 48: return 32, 48, "grid"
    if stem.startswith("CHAR_") and w == 128 and h == 144: return 32, 48, "grid"   # 검은옷어른 3줄
    return w, h, "single"

def empty(im):
    return im.getbbox() is None

count = 0
for p in sorted(src.rglob("*.png")):
    out_dir = dst / p.parent.name
    out_dir.mkdir(parents=True, exist_ok=True)
    im = Image.open(p).convert("RGBA")
    cw, ch, kind = cell_of(p.stem, *im.size)
    assert im.width % cw == 0 and im.height % ch == 0, (p.name, im.size, cw, ch)
    if kind == "single":
        shutil.copyfile(p, out_dir / p.name); count += 1; continue
    cols, rows = im.width // cw, im.height // ch
    if kind == "walk": assert rows == 4 and cols == 4, (p.name, rows, cols)
    n = 0
    for r in range(rows):
        for c in range(cols):
            piece = im.crop((c * cw, r * ch, (c + 1) * cw, (r + 1) * ch))
            if kind == "walk": name = f"{p.stem}_{DIRS[r]}_{c}"
            elif kind == "tile": name = f"{p.stem}_r{r}c{c}"
            else:
                if empty(piece): continue
                name = f"{p.stem}_{n}"; n += 1
            piece.save(out_dir / f"{name}.png"); count += 1
print("pieces", count)
