"""폐병원 프롬프트 19개를 '통째로 복사해서 붙여 넣는' 파일 하나씩으로 만든다 (추가5)."""
import sys, pathlib, zipfile

out = pathlib.Path(sys.argv[1]); out.mkdir(parents=True, exist_ok=True)

STYLE = ("Top-down 3/4 view pixel art for a 2D horror-mystery game set inside a dream of an abandoned Korean hospital, "
         "closed for twenty years. Everything is old, dusty and decaying: cracked floors, peeling paint, water stains, rust, "
         "torn plastic, broken glass, scattered papers. Quiet and sad rather than gory — no gore, no graffiti, no readable letters. "
         "Cold palette: slate blue, gray-green, sickly pale green fluorescent light, rust brown, deep navy shadows.")
RULES = ("Strict hand-pixeled art, as if a human pixel artist placed every pixel in Aseprite. Exact square pixel grid, "
         "no sub-pixels, no blur, no soft gradients, no glow, no noise, no random speckles, no texture overlays. Max 24 colors. "
         "Flat color clusters with 2-3 shade steps. Selective outline one shade darker than the fill, not pure black. "
         "Slightly chunky, imperfect shapes like a small indie RPG from 2016-2020.")
TILE_FLOOR = ("Layout: exact 32x32 pixel grid, 4 columns x 4 rows, every tile seamless when repeated, no characters.\n"
              "Row 1: four clean-ish floor variations. Row 2: four cracked floor variations. Row 3: {r3}. Row 4: {r4}.")
TILE_WALL = ("Layout: exact 32x32 pixel grid, 4 columns x 4 rows, no characters.\n"
             "Row 1: four wall-face variations. Row 2: {r2}. Row 3: four wall-top tiles (wall thickness seen from above, dark). Row 4: four wall corner pieces.")
PROP = "Prop sheet for {room}, 4 columns x 4 rows, each prop in its own 32x32 cell unless a size is given, transparent background:\n{items}"

P = []   # (파일 이름, 저장할 그림 이름, 본문)
def floor(n, save, desc, r3, r4): P.append((n, save, desc + "\n" + TILE_FLOOR.format(r3=r3, r4=r4)))
def wall(n, save, desc, r2): P.append((n, save, desc + "\n" + TILE_WALL.format(r2=r2)))
def prop(n, save, room, items): P.append((n, save, PROP.format(room=room, items=items)))

# ── 3층
floor("01_3층_바닥", "TILE2_3층_병동_바닥.png",
      "Abandoned ward floor: pale green-gray vinyl tiles with a faded checker pattern, black scuff marks, long cracks, some tiles missing showing gray concrete underneath, a dried brown puddle, dust drifted into corners, rubble chunks.",
      "lifted tiles and water puddles", "collapsed edges and rubble")
wall("02_3층_벽", "TILE2_3층_병동_벽.png",
     "Abandoned ward walls: cream paint peeling off in curls over pale green lower paneling with a rusted metal handrail, long brown water streaks from the ceiling, black mold in the corners.",
     "a window with broken glass and moonlight, a window with boarded planks, a ward door with a small cracked window and a blank number plate, a double swing door with torn rubber seals")
P.append(("03_바닥흔적", "DECAL_바닥.png",
          "Floor decal sheet: 4 columns x 4 rows, each decal in its own 32x32 cell, transparent background, lying flat on the floor:\n"
          "scattered medical papers, a torn patient chart, broken glass shards, a shattered IV bottle, a fallen fluorescent tube, rubble and plaster chunks, a dried dark stain, a small water puddle with reflection, a trail of muddy footprints, a dropped rubber glove, spilled pill capsules, a torn curtain piece, dead leaves, a broken clipboard, an empty wheel lying alone, a crushed paper cup."))
prop("04_병실가구", "PROP_병실.png", "an abandoned hospital ward",
     "hospital bed with a stained torn mattress and bent rails (32x64), overturned hospital bed (64x32), torn privacy curtain on a ceiling track (32x48), rusted bedside cabinet with an open drawer, IV pole with an empty bag, toppled IV pole, wheelchair missing a wheel, old dark CRT patient monitor, rusted metal chair, plastic vase with dead stems, small TV on a wall arm, pile of folded yellowed sheets, broken window blind on the floor, call button cord hanging, dusty stuffed animal left on a bed, metal bed tray table.")
prop("05_간호사실가구", "PROP_간호사실.png", "an abandoned nurse station",
     "L-shaped nurse station counter with scattered papers (64x32), rolling office chair tipped over, wall shelves with chart binders (32x48), medicine cart with open drawers, old desktop computer with a cracked monitor, phone with the cord pulled out, stopped wall clock, mug with dried coffee, corkboard covered in blank sticky notes, stack of patient files, small refrigerator with a red cross symbol, dead potted plant, hospital whiteboard with a smudged patient grid (64x32, no readable text), old brass key with a paper tag (16x16), filing tray, fallen chart rack.")
prop("06_처치실가구", "PROP_처치실.png", "an abandoned treatment room",
     "stainless steel treatment table (64x32), glass medicine cabinet with cracked doors (32x48), stretcher with a stained sheet (64x32), dressing cart with gauze and bottles, sharps box, yellow medical waste bin, sink with a rusted faucet, oxygen tank on a stand, empty glass bottles, scattered gauze rolls, coiled rubber tubing, overturned stool, roll of white bandage with a first aid box, wall-mounted hand sanitizer, small steel wall safe with a 4-digit keypad, framed picture of a big tree on a hill.")
# ── 2층
floor("07_2층_바닥", "TILE2_2층_검사층_바닥.png",
      "Abandoned examination floor: dull gray terrazzo with blue-gray speckles, rust rings where equipment was removed, faded yellow floor guide lines half erased, cracks, a dark water puddle reflecting light, broken ceiling tile pieces.",
      "stains and water puddles", "collapsed edges and fallen ceiling debris")
wall("08_2층_벽", "TILE2_2층_검사층_벽.png",
     "Abandoned examination walls: white glossy wall tiles with many tiles fallen off showing gray grout and concrete, rust streaks, a crooked empty notice board, exposed pipes and hanging wires along the top.",
     "a window with a torn blind, a window with cracked frosted glass, a heavy lead-lined X-ray room door, an operating room double door with round windows")
prop("09_수술실가구", "PROP_수술실.png", "an abandoned operating room",
     "operating table with a torn pad (64x32), big round surgical light hanging crooked seen from above (64x64), anesthesia machine with dangling tubes (32x48), instrument tray on a stand, scrub sink trough (64x32), floor drain grate, green surgical drape on the floor, metal kick bucket, instrument cabinet with glass doors (32x48), rusted surgical lamp stand, broken monitor on a cart, dropped surgical mask, oxygen cylinder, empty IV pole, rolling stool, scattered empty instrument trays.")
prop("10_검사실가구", "PROP_검사실.png", "an abandoned examination and records area",
     "X-ray machine arm (32x64), lead apron hanging on a rack, X-ray film viewer light box on the wall with a blank film, tall metal shelving full of file boxes (32x48), toppled shelf with boxes spilled (64x32), filing cabinet with half-open drawers (32x48), rolling library ladder, microscope on a lab bench (64x32), empty blood sample rack, centrifuge, specimen fridge with the door open (32x48), stack of file boxes, loose X-ray films on the floor, electrical breaker box with one empty fuse slot and a lever (32x48), one old glass fuse (16x16), staff elevator door with a card reader (32x48).")
prop("11_소아병동가구", "PROP_소아병동.png", "an abandoned children's ward (faded pastel toys allowed)",
     "small child bed with a faded animal-print blanket (32x48), crib with peeling paint (32x48), wooden toy box with crayons and blocks spilling out, rocking horse with chipped paint, big worn teddy bear with one missing button eye, child-height sink, board of crayon drawings with no text, small table with tiny chairs (64x32), hanging mobile toy seen from above, deflated balloon on the floor, scattered toy blocks, a small red rain boot, toy xylophone, picture book left open, nightlight shaped like a moon, small hospital gown on a hook.")
prop("12_원장실가구", "PROP_원장실.png", "an abandoned hospital director's office",
     "heavy wooden desk with papers (64x32), leather chair with a torn seat, glass-door bookcase (32x48), framed certificates on the wall with no text, coat stand with an old white coat (32x48), dead potted ficus (32x48), globe on a stand, metal cabinet, desk lamp knocked over, stack of old newspapers, wall family photo frame with faces too small to see, the same frame lifted off showing a small steel wall safe with a 4-digit keypad, the safe with its door open and empty, white plastic staff card with a blue stripe (16x16), rug with a worn pattern (64x32, flat), old rotary phone.")
# ── 1층
floor("13_1층_바닥", "TILE2_1층_로비_바닥.png",
      "Abandoned lobby floor: large cream marble-look tiles with dark grime between them, long cracks, leaves and dirt blown in from outside, a dried muddy footprint trail, a big water puddle, broken glass near the entrance.",
      "leaves, mud and puddles", "broken glass and collapsed edges")
wall("14_1층_벽", "TILE2_1층_로비_벽.png",
     "Abandoned lobby walls: two-tone wall, pale beige above and dark teal wood paneling below, peeling wallpaper, water damage, an empty clock mount, a faded rectangle where a sign used to hang.",
     "a tall lobby window with broken glass and vines creeping in, a window covered with yellowed newspaper, glass entrance doors chained shut, a rolling metal entrance shutter with a small keypad")
prop("15_로비가구", "PROP_로비.png", "an abandoned hospital lobby and waiting room",
     "long row of connected waiting chairs with some seats broken (64x32), reception counter with a cracked glass window (64x32), number ticket machine, old wall TV with a dark screen (48x32), the same wall TV glowing with pale static (48x32), information stand, rusted vending machine with broken glass (32x48), old pay phone, large dead potted plant (32x48), spilled magazine rack, fallen wet floor sign, wheelchair rack (64x32), visitor logbook open on a counter, chalkboard with smudged chalk scribbles and no readable text (64x32), small note taped to a wall, square stone pillar (32x48).")
prop("16_응급실가구", "PROP_응급실.png", "an abandoned emergency room",
     "emergency bed surrounded by a torn curtain (32x48), ceiling curtain track with ripped green curtains (64x32), crash cart with drawers hanging out, defibrillator on a cart, oxygen cylinders on a rack (32x48), overturned stretcher (64x32), wall suction unit, scattered bandage packages, IV pole, triage desk (64x32), blood pressure monitor on a stand, fallen chart rack, wheelchair, rolling screen divider (32x48), dropped stethoscope, empty medicine boxes.")
# ── 공용
floor("17_비상계단_바닥", "TILE2_계단_바닥.png",
      "Emergency stairwell: bare concrete floor with exposed rebar in a broken corner, a rusty railing, a fallen fluorescent tube shattered on the floor, heavy green-gray stair door with a padlock and chain.",
      "stair steps going down (use all four tiles as one staircase)", "railing pieces and rubble")
P.append(("18_벽장식", "DECAL_벽.png",
          "Wall decal sheet: 4 columns x 4 rows, each in its own 32x32 cell, transparent background, placed on wall faces:\n"
          "faded health poster with no readable text, torn room number plate, green emergency exit sign shape with a running-man pictogram and no text, red fire alarm bell, fire extinguisher in a wall box, crooked wall clock, long water stain, black mold patch, peeling paint curl, crack running down, faint handprint smear (not bloody), hanging loose wires, ventilation grate, crooked framed picture of a tree, broken mirror, hand sanitizer dispenser."))
P.append(("19_빛웅덩이", "LIGHT_빛.png",
          "Light pool sheet: 5 light pools in a row, each 64x64, transparent background, lying flat on the floor, drawn with hard dithered steps and no smooth gradient:\n"
          "cold blue moonlight square from a window with window-frame shadow lines, pale green light pool under a flickering fluorescent tube, small green glow under an emergency exit sign, warm yellow light leaking from under a door as a thin strip, small red blinking light glow."))

for name, save, body in P:
    text = f"[저장 이름: {save}]\n[아래를 통째로 복사해서 붙여 넣기]\n\n{STYLE}\n\n{body}\n\n{RULES}\n"
    (out / f"{name}.txt").write_text(text, encoding="utf-8-sig")
(out / "00_순서.txt").write_text(
    "폐병원 프롬프트 19개. 파일 하나 = 그림 하나.\n"
    "파일을 열어서 [아래를 통째로…] 밑부분을 전부 복사 → GPT에 붙여 넣기 → 나온 그림을 [저장 이름]으로 저장.\n\n"
    "만드는 순서: 01~06 (3층, 시작층) → 07~12 (2층) → 13~16 (1층) → 17~19 (공용)\n"
    "칸이 조금 삐뚤어도 괜찮다. 다 만들면 zip이나 채팅으로 보내기.\n", encoding="utf-8-sig")
z = out.parent / (out.name + ".zip")
with zipfile.ZipFile(z, "w", zipfile.ZIP_DEFLATED) as zf:
    for p in sorted(out.iterdir()): zf.write(p, out.name + "/" + p.name)
assert len(P) == 19, len(P)
print(len(P), "files")
