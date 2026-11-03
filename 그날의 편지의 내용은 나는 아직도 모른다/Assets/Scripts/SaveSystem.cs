using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 저장: 스테이지 시작할 때와 체크포인트를 지날 때 자동 저장. 제목 화면의 "이어하기" 로 불러온다.
public static class SaveSystem
{
    [Serializable]
    class Data
    {
        public string nickname, scene;
        public bool hasPos;
        public float x, y;
        public int memory, heart, guilt;
        public List<string> items = new List<string>(), flags = new List<string>(), letters = new List<string>();
    }

    const string Key = "save";
    public static Vector3? PendingPosition;   // 불러온 뒤 주인공이 설 자리

    public static bool HasSave => PlayerPrefs.HasKey(Key);

    public static void Save()
    {
        var d = new Data
        {
            nickname = GameState.Nickname,
            scene = SceneManager.GetActiveScene().name,
            items = new List<string>(GameState.Items),
            flags = new List<string>(GameState.Flags),
            letters = new List<string>(GameState.ReadLetters),
            memory = GameState.Memory, heart = GameState.Heart, guilt = GameState.Guilt,
        };
        if (Checkpoint.Last.HasValue)
        {
            d.hasPos = true;
            d.x = Checkpoint.Last.Value.x;
            d.y = Checkpoint.Last.Value.y;
        }
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(d));
        PlayerPrefs.Save();
    }

    public static void Load()
    {
        if (!HasSave) return;
        var d = JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key));
        GameState.Reset(d.nickname);
        GameState.Items.UnionWith(d.items);
        GameState.Flags.UnionWith(d.flags);
        GameState.ReadLetters.AddRange(d.letters);
        GameState.Memory = d.memory;
        GameState.Heart = d.heart;
        GameState.Guilt = d.guilt;
        PendingPosition = d.hasPos ? new Vector3(d.x, d.y) : (Vector3?)null;
        Fader.LoadScene(d.scene);
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }

    public static void MarkEnding(string id)
    {
        PlayerPrefs.SetInt("ending_" + id, 1);
        PlayerPrefs.Save();
    }

    public static bool SawEnding(string id) => PlayerPrefs.GetInt("ending_" + id, 0) == 1;
}
