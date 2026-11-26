# 도구

그림을 잘라 Unity 에 넣고, 지도를 만드는 파이썬 스크립트 (Pillow 필요).

- `cut_art.py <받은그림폴더> <프로젝트>/Assets/Art/Game` — 걷기 시트(4x4) · 띠 · 타일을 칸마다 자른다
- `cut_run.py <GPT 시트> <출력폴더> <이름> 46` — 흰 배경 큰 시트를 32x48 칸 16개로 (배경 지우기, 발 맞추기)
- `cut_hospital.py <받은그림폴더> <프로젝트>/Assets/Art/Game` — 폐병원 TILE2 · PROP · DECAL · LIGHT
- `maps_hospital.py <출력폴더>` — 폐병원 3층·2층·1층 지도 + 검사(모두 닿는지, 잠긴 문 없이 못 가는지)
- `make_prompts5.py <출력폴더>` — 폐병원 그림 프롬프트 19개 (복사용 파일)

자른 뒤 Unity 메뉴 **남겨진편지 → 그림 연결하기**, 그다음 **모든 장면 만들기** 또는 **다시 만들기**.
