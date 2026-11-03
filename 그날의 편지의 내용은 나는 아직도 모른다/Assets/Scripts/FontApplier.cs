using TMPro;
using UnityEngine;

// GameArt 의 한글 폰트를 화면(UI)의 모든 글씨에 적용한다.
public class FontApplier : MonoBehaviour
{
    void Awake()
    {
        var art = GameArt.Current;
        if (art == null || art.font == null) return;
        foreach (var t in GetComponentsInChildren<TMP_Text>(true)) t.font = art.font;
    }
}
