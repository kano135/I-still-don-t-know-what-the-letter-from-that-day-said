using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 가슴 뚫린 귀신의 손잡기. 주인공에게 붙는다.
// Space: 귀신이 가까이 있으면 손을 잡는다/놓는다.
// 잡는 동안: 귀신들에게 안 보임(Veiled), 천천히 걷기, "온기" 게이지 감소 → 0 이면 풀림. 뛰면 풀림.
// 놓으면: 게이지가 천천히 다시 찬다. 귀신은 그 자리에 선다.
[RequireComponent(typeof(PlayerController))]
public class HandHold : MonoBehaviour
{
    public static bool Veiled { get; private set; }
    public bool Holding => holding;
    public float Warmth => warmth;

    public Transform companion;          // 가슴 뚫린 귀신 (비활성화되면 잡을 수 없음)
    public float holdSeconds = 7f;       // 가득 찬 게이지로 잡고 있을 수 있는 시간
    public float refillSeconds = 4f;     // 0 에서 가득 찰 때까지
    public float reach = 1.6f;
    public float slow = 0.55f;

    PlayerController player;
    float warmth = 1f;
    bool holding;
    Image bar;
    GameObject barRoot;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        Veiled = false;
        MakeBar();
    }

    void OnDestroy() => Veiled = false;

    void Update()
    {
        bool companionHere = companion && companion.gameObject.activeInHierarchy;
        var kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame && !DialogueManager.IsOpen && companionHere)
        {
            if (holding) Release();
            else if (Vector2.Distance(transform.position, companion.position) < reach && warmth > 0.1f) Grab();
        }
        if (holding && (!companionHere || player.IsRunning || player.IsHidden)) Release();

        if (holding)
        {
            warmth -= Time.deltaTime / holdSeconds;
            if (warmth <= 0) { warmth = 0; Release(); }
            // 귀신은 손잡은 채 바로 옆에 붙어 따라온다
            Vector3 target = transform.position + (Vector3)(-player.Facing.normalized * 0.7f) + Vector3.right * 0.25f;
            companion.position = Vector3.Lerp(companion.position, target, Time.deltaTime * 10f);
        }
        else warmth = Mathf.Min(1f, warmth + Time.deltaTime / refillSeconds);

        if (barRoot) barRoot.SetActive(companionHere && (holding || warmth < 1f));
        if (bar) bar.fillAmount = warmth;
    }

    // Space 와 같음 (시연 자동 플레이용)
    public void Toggle()
    {
        if (!companion || !companion.gameObject.activeInHierarchy) return;
        if (holding) Release();
        else if (Vector2.Distance(transform.position, companion.position) < reach && warmth > 0.1f) Grab();
    }

    void Grab()
    {
        holding = true;
        Veiled = true;
        player.speedMultiplier = slow;
        Sound.Play("숨기");
    }

    void Release()
    {
        holding = false;
        Veiled = false;
        player.speedMultiplier = 1f;
    }

    void MakeBar()
    {
        var canvas = new GameObject("온기", typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        barRoot = new GameObject("온기 틀", typeof(Image));
        barRoot.transform.SetParent(canvas.transform, false);
        var bg = barRoot.GetComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.55f);
        var rt = bg.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.06f);
        rt.sizeDelta = new Vector2(320, 18);
        bar = new GameObject("온기 막대", typeof(Image)).GetComponent<Image>();
        bar.transform.SetParent(barRoot.transform, false);
        var tex = Texture2D.whiteTexture;
        bar.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);
        bar.type = Image.Type.Filled;
        bar.fillMethod = Image.FillMethod.Horizontal;
        bar.color = new Color(1f, 0.78f, 0.55f, 0.9f);
        var br = bar.rectTransform;
        br.anchorMin = Vector2.zero; br.anchorMax = Vector2.one;
        br.offsetMin = new Vector2(3, 3); br.offsetMax = new Vector2(-3, -3);
        barRoot.SetActive(false);
    }
}
