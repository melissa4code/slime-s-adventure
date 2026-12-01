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
    }

    public override bool RuleMatch(int neighbor, TileBase tile)
    {
        if (neighbor == Neighbor.FloorTile)
        {
            return floorTiles.Contains(tile) || tile is FloorTiles;
        }
        else if (neighbor == Neighbor.NotFloorTile)
        {
            return tile == null;
        }

        return base.RuleMatch(neighbor, tile);
    }
}
