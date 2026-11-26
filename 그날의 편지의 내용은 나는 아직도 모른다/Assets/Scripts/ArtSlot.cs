using UnityEngine;
using UnityEngine.UI;

// 이 물체의 그림을 GameArt 에서 이름(artName)으로 찾아 끼운다.
// 캐릭터면 움직이는 방향에 맞춰 걷기 프레임을 돌린다.
public class ArtSlot : MonoBehaviour
{
    public string artName;
    public float framesPerSecond = 8f;

    SpriteRenderer sr;
    Rigidbody2D rb;
    PlayerController player;
    GameArt.Character character;
    Vector2 facing = Vector2.down;
    float frameTime;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponentInParent<Rigidbody2D>();
        player = GetComponentInParent<PlayerController>();
        var art = GameArt.Current;
        if (art == null) return;

        character = art.FindCharacter(artName);
        if (character != null && !Has(character.down) && !Has(character.right)) character = null;

        Sprite sprite = character != null ? First(character) : art.FindSprite(artName);
        if (sprite == null) return;

        // 진짜 그림이 들어오면 임시 네모의 색/크기는 버린다.
        transform.localScale = Vector3.one;
        if (sr) { sr.sprite = sprite; sr.color = Color.white; }
        var img = GetComponent<Image>();
        if (img)
        {
            img.sprite = sprite;
            img.color = Color.white;
            if (sprite.border != Vector4.zero) img.type = Image.Type.Sliced;
        }
    }

    void LateUpdate()
    {
        if (character == null || sr == null) return;
        Vector2 v = rb ? rb.linearVelocity : Vector2.zero;
        bool moving = v.sqrMagnitude > 0.01f;
        if (moving) facing = Mathf.Abs(v.x) > Mathf.Abs(v.y) ? new Vector2(Mathf.Sign(v.x), 0) : new Vector2(0, Mathf.Sign(v.y));

        bool running = moving && player && player.IsRunning;
        Sprite[] frames = Pick(running, out bool flip);
        if (running && !Has(frames)) frames = Pick(false, out flip);
        if (!Has(frames)) { frames = Has(character.down) ? character.down : character.right; flip = false; }

        frameTime = moving ? frameTime + Time.deltaTime * framesPerSecond * (running ? 1.6f : 1f) : 0;
        sr.sprite = frames[(int)frameTime % frames.Length];
        sr.flipX = flip;
    }

    Sprite[] Pick(bool run, out bool flip)
    {
        flip = false;
        var c = character;
        if (facing.y > 0) return run ? c.runUp : c.up;
        if (facing.y < 0) return run ? c.runDown : c.down;
        if (facing.x > 0) return run ? c.runRight : c.right;
        var left = run ? c.runLeft : c.left;
        if (Has(left)) return left;
        flip = true;
        return run ? c.runRight : c.right;
    }

    static bool Has(Sprite[] f) => f != null && f.Length > 0 && f[0] != null;
    static Sprite First(GameArt.Character c) => Has(c.down) ? c.down[0] : c.right[0];
}
