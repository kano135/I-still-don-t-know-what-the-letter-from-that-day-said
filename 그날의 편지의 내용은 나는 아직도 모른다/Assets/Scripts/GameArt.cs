using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// 게임의 모든 그림과 폰트를 모아두는 곳.
// Assets/Resources/GameArt.asset 하나에서 칸마다 그림을 넣으면 게임 전체에 적용된다.
// 칸이 비어 있으면 임시 네모가 그대로 보인다.
[CreateAssetMenu(menuName = "남겨진편지/그림 세트")]
public class GameArt : ScriptableObject
{
    [Serializable]
    public class Character
    {
        public string name;
        [Tooltip("걷기 프레임. 첫 장 = 서 있는 모습")]
        public Sprite[] down, up, left, right;
        [Tooltip("뛰기 프레임 (비우면 걷기 그림을 빠르게 돌림)")]
        public Sprite[] runDown, runUp, runLeft, runRight;
    }

    [Serializable]
    public class Item
    {
        public string name;
        public Sprite sprite;
    }

    [Header("한글 폰트 (TextMeshPro 폰트 에셋)")]
    public TMP_FontAsset font;

    [Header("타일")]
    public Sprite floor;
    public Sprite wall;

    [Header("캐릭터 (왼쪽을 비우면 오른쪽 그림을 뒤집어 씀)")]
    public List<Character> characters = new List<Character>();

    [Header("물건, 화면(UI), 회상 그림")]
    public List<Item> items = new List<Item>();

    static GameArt current;
    public static GameArt Current => current != null ? current : (current = Resources.Load<GameArt>("GameArt"));

    public Character FindCharacter(string n) => characters.Find(c => c.name == n);
    public Sprite FindSprite(string n) => items.Find(i => i.name == n)?.sprite;
}
