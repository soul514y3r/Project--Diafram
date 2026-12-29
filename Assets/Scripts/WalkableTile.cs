using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "2D/Tiles/Walkable Tile")]
public class WalkableTile : Tile
{
    public string tileTag;
    public bool isWalkable = true;
}


