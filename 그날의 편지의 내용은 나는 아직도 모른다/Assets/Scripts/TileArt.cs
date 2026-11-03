using UnityEngine;
using UnityEngine.Tilemaps;

// GameArt 의 바닥/벽 그림을 타일에 끼운다.
public class TileArt : MonoBehaviour
{
    public Tile floorTile;
    public Tile wallTile;

    void Awake()
    {
        var art = GameArt.Current;
        if (art == null) return;
        Apply(floorTile, art.floor);
        Apply(wallTile, art.wall);
        foreach (var map in GetComponentsInChildren<Tilemap>()) map.RefreshAllTiles();
    }

    static void Apply(Tile tile, Sprite sprite)
    {
        if (tile == null || sprite == null) return;
        tile.sprite = sprite;
        tile.color = Color.white;
    }
}
