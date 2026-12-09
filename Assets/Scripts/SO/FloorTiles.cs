using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Rule Tiles/Floor Tile")]
public class FloorTiles : RuleTile<FloorTiles.Neighbor>
{
    public List<TileBase> wallTiles = new List<TileBase>();

    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
        public const int WallTile = 3;
    }

    public override bool RuleMatch(int neighbor, TileBase tile)
    {
        if (neighbor == Neighbor.WallTile)
        {
            return tile is WallTiles || wallTiles.Contains(tile);
        }

        return base.RuleMatch(neighbor, tile);
    }
}
