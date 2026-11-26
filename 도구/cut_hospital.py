"""폐병원 타일·가구 시트를 잘라 Unity 로.
TILE2_* (32 칸 4x4) → 타일/<이름>_r<행>c<열>.png
PROP_*  (64 칸 4x4) → 폐병원/<이름>_<칸번호 0~15>.png  (그림 둘레 빈 곳은 잘라 냄, 빈 칸은 건너뜀)
DECAL_* (32 칸 4x4) → 폐병원/<이름>_<칸번호>.png
LIGHT_* (64 칸 한 줄) → 폐병원/<이름>_<번호>.png
"""
import sys, pathlib
from PIL import Image

src, dst = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
(dst / "타일").mkdir(parents=True, exist_ok=True); (dst / "폐병원").mkdir(parents=True, exist_ok=True)
n = 0
for p in sorted(src.rglob("*.png")):
    im = Image.open(p).convert("RGBA")
    stem = p.stem
    if stem.startswith("TILE2_"):
        for r in range(im.height // 32):
            for c in range(im.width // 32):
                im.crop((c * 32, r * 32, c * 32 + 32, r * 32 + 32)).save(dst / "타일" / f"{stem}_r{r}c{c}.png"); n += 1
        continue
    cell = 64 if stem.startswith(("PROP_", "LIGHT_")) else 32
    cols, rows = im.width // cell, im.height // cell
    for r in range(rows):
        for c in range(cols):
            piece = im.crop((c * cell, r * cell, c * cell + cell, r * cell + cell))
            box = piece.getchannel("A").point(lambda v: 255 if v > 16 else 0).getbbox()
            if not box: continue
            if stem.startswith("PROP_"): piece = piece.crop(box)       # 가구는 둘레 빈 곳 잘라서 실제 크기로
            piece.save(dst / "폐병원" / f"{stem}_{r * cols + c}.png"); n += 1
print("pieces", n)
