using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 손전등: "손전등" 아이템이 있으면 F 로 켜고 끈다.
// 배터리가 닳고, 끄면 천천히 찬다. 비추면 괴물이 멈추고 계속 비추면 사라진다.
[RequireComponent(typeof(PlayerController))]
public class Flashlight : MonoBehaviour
{
    public Light2D beam;
    public float range = 5f;
    public float angle = 50f;
    public float batterySeconds = 8f;
    public float rechargePerSecond = 0.5f;
    public LayerMask wallMask;
    public Image batteryBar;          // Fill 방식 이미지 (부모째로 숨김/표시)

    PlayerController player;
    float battery;
    bool on;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        battery = batterySeconds;
        if (beam) beam.enabled = false;
    }

    void Update()
    {
        bool has = GameState.HasItem("손전등");
        if (batteryBar)
        {
            batteryBar.transform.parent.gameObject.SetActive(has);
            batteryBar.fillAmount = battery / batterySeconds;
        }

        var kb = Keyboard.current;
        if (has && kb != null && kb.fKey.wasPressedThisFrame && !player.IsHidden && !PauseMenu.IsOpen)
        {
            on = !on && battery > 0.5f;
            Sound.Play("손전등");
        }
        if (player.IsHidden) on = false;

        battery = on ? battery - Time.deltaTime : Mathf.Min(batterySeconds, battery + rechargePerSecond * Time.deltaTime);
        if (battery <= 0) { battery = 0; on = false; }

        if (beam)
        {
            beam.enabled = on;
            beam.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(player.Facing.y, player.Facing.x) * Mathf.Rad2Deg - 90);
        }
        if (!on) return;

        Vector2 origin = transform.position;
        for (int i = Monster.All.Count - 1; i >= 0; i--)
        {
            var m = Monster.All[i];
            Vector2 to = (Vector2)m.transform.position - origin;
            if (to.magnitude > range || Vector2.Angle(player.Facing, to) > angle / 2) continue;
            if (Physics2D.Linecast(origin, m.transform.position, wallMask)) continue;
            m.HitByLight(Time.deltaTime);
        }
    }
}
