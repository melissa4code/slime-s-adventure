using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Rule Tiles/Wall Tile")]
public class WallTiles : RuleTile<WallTiles.Neighbor>
{
    public List<TileBase> floorTiles = new List<TileBase>();

    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
        public const int FloorTile = 3;
        public const int NotFloorTile = 4;
        public const int NullTile = 5;
    }

    public override bool RuleMatch(int neighbor, TileBase tile)
    {
        switch (neighbor)
        {
            case Neighbor.FloorTile:
                return IsFloorTile(tile);
            case Neighbor.NotFloorTile:
                return !IsFloorTile(tile);
            case Neighbor.NullTile:
                return tile == null;
        }

        return base.RuleMatch(neighbor, tile);
    }

    bool IsFloorTile(TileBase tile)
    {
        return floorTiles.Contains(tile) || tile is FloorTiles;
    }
}
