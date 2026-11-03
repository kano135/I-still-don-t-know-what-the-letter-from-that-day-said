using System;
using System.Collections.Generic;
using UnityEngine;

// 게임의 모든 소리를 모아두는 곳. Assets/Resources/GameSound.asset 에서 칸마다 소리 파일을 넣는다.
// 칸이 비어 있으면 그 소리만 안 난다.
[CreateAssetMenu(menuName = "남겨진편지/소리 세트")]
public class GameSound : ScriptableObject
{
    [Serializable]
    public class Clip
    {
        public string name;
        public AudioClip clip;
        [Range(0, 1)] public float volume = 1f;
    }

    [Header("효과음")]
    public List<Clip> effects = new List<Clip>();
    [Header("배경음악")]
    public List<Clip> music = new List<Clip>();

    static GameSound current;
    public static GameSound Current => current != null ? current : (current = Resources.Load<GameSound>("GameSound"));
}

// 어디서든 Sound.Play("피격"), Sound.PlayMusic("병원") 으로 쓴다.
public static class Sound
{
    static AudioSource sfx, bgm;
    static string bgmName;

    public static void Play(string name)
    {
        var c = Find(false, name);
        if (c == null) return;
        Ensure();
        sfx.PlayOneShot(c.clip, c.volume);
    }

    public static void PlayMusic(string name)
    {
        if (name == bgmName) return;
        Ensure();
        bgmName = name;
        var c = Find(true, name);
        if (c == null) { bgm.Stop(); return; }
        bgm.clip = c.clip;
        bgm.volume = c.volume;
        bgm.Play();
    }

    static void Ensure()
    {
        if (sfx) return;
        var go = new GameObject("소리");
        UnityEngine.Object.DontDestroyOnLoad(go);
        sfx = go.AddComponent<AudioSource>();
        bgm = go.AddComponent<AudioSource>();
        bgm.loop = true;
    }

    static GameSound.Clip Find(bool music, string name)
    {
        var set = GameSound.Current;
        if (set == null || string.IsNullOrEmpty(name)) return null;
        return (music ? set.music : set.effects).Find(c => c.name == name && c.clip != null);
    }
}
