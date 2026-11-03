using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// I 키: 가진 물건과 읽은 편지 목록.
public class InventoryUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text list;

    void Awake() => panel.SetActive(false);

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !kb.iKey.wasPressedThisFrame) return;
        panel.SetActive(!panel.activeSelf);
        if (panel.activeSelf)
            list.text = "[ 가진 것 ]\n" + string.Join("\n", GameState.Items) +
                        "\n\n[ 읽은 편지 ]\n" + string.Join("\n", GameState.ReadLetters);
    }
}
