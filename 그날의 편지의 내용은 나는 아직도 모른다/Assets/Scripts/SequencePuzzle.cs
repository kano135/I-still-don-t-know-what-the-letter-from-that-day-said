using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 정해진 순서로 켜야 하는 것들 (TV 3대 등). 틀리면 처음부터.
public class SequencePuzzle : MonoBehaviour
{
    public int count = 3;
    [TextArea(2, 5)] public string[] linesWrong = { "(치직— 전부 꺼져 버렸다.)" };
    public UnityEvent onSolved = new UnityEvent();
    public UnityEvent onReset = new UnityEvent();
    int next;
    bool solved;

    public bool Press(int index)
    {
        if (solved) return true;
        if (index != next)
        {
            next = 0;
            DialogueManager.Show(linesWrong);
            onReset.Invoke();
            return false;
        }
        next++;
        if (next >= count) { solved = true; onSolved.Invoke(); }
        return true;
    }
}
