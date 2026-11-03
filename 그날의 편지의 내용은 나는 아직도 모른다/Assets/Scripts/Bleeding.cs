using System.Collections.Generic;
using UnityEngine;

// 출혈: 느려지고, 걸을 때 핏자국이 남는다. 붕대의 onInteract 에 Stop() 을 연결하면 멈춘다.
[RequireComponent(typeof(PlayerController))]
public class Bleeding : MonoBehaviour
{
    public bool isBleeding = true;
    [Range(0.2f, 1f)] public float slow = 0.65f;
    public float dropEvery = 0.5f;
    public int maxDrops = 40;
    public Sprite placeholderDrop;   // GameArt 에 "핏자국" 그림이 없을 때 쓰는 네모

    PlayerController player;
    float timer;
    readonly Queue<GameObject> drops = new Queue<GameObject>();

    void Awake() => player = GetComponent<PlayerController>();

    void Update()
    {
        player.speedMultiplier = isBleeding ? slow : 1f;
        if (!isBleeding || !player.IsMoving) return;
        timer += Time.deltaTime;
        if (timer < dropEvery) return;
        timer = 0;
        drops.Enqueue(SpawnDrop());
        if (drops.Count > maxDrops)
        {
            var old = drops.Dequeue();
            if (old) Destroy(old);
        }
    }

    GameObject SpawnDrop()
    {
        var go = new GameObject("핏자국");
        go.transform.position = transform.position + (Vector3)(Random.insideUnitCircle * 0.15f);
        var sr = go.AddComponent<SpriteRenderer>();
        var art = GameArt.Current ? GameArt.Current.FindSprite("핏자국") : null;
        sr.sprite = art ? art : placeholderDrop;
        sr.color = art ? Color.white : new Color(0.55f, 0f, 0f);
        sr.sortingOrder = -8;
        if (!art) go.transform.localScale = Vector3.one * 0.25f;
        go.AddComponent<BloodDrop>();
        return go;
    }

    public void Stop() => isBleeding = false;
}
