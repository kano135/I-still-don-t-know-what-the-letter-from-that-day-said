using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SequenceStep : MonoBehaviour, IInteractable
{
    public SequencePuzzle puzzle;
    public int index;
    [TextArea(2, 5)] public string[] linesOn = { "(찰칵. 화면에 지직거리는 빛이 들어온다.)" };
    public Sprite onSprite;
    Sprite offSprite;
    SpriteRenderer sr;
    bool on;

    void Start() { sr = GetComponent<SpriteRenderer>(); offSprite = sr ? sr.sprite : null; puzzle.onReset.AddListener(TurnOff); }

    public void Interact(PlayerController player)
    {
        if (on) { DialogueManager.Show(new[] { "(켜져 있다.)" }); return; }
        if (!puzzle.Press(index)) return;
        on = true;
        if (sr) sr.color = new Color(0.8f, 1f, 0.9f);
        DialogueManager.Show(linesOn);
    }

    void TurnOff() { on = false; if (sr) sr.color = Color.white; }
}
