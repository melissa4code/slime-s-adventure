using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

/// <summary>
/// Visualizes a generated dungeon
/// </summary>
public class TilemapVisualizer : MonoBehaviour
{
    [SerializeField]
    private Tilemap floorTilemap, wallTilemap;

    [SerializeField]
    private TileBase floorTile, wallTile;
    [SerializeField]
    private TileBase[] colourTiles;

    /// <summary>
    /// Sets all the tiles in the floor positions to a floor tile.
    /// </summary>
    /// <param name="floorPositions">Generated dungeon map</param>
    public void PaintFloorTiles(IEnumerable<Vector2Int> floorPositions)
    {
        PaintTiles(floorPositions, floorTilemap, floorTile);
    }

    /// <summary>
    /// Paints a list of tiles on a tilemap to the desired tile.
    /// </summary>
    /// <param name="positions">List of positions to paint</param>
    /// <param name="tilemap">The tilemap to paint</param>
    /// <param name="tile">The tile to use</param>
    private void PaintTiles(IEnumerable<Vector2Int> positions, Tilemap tilemap, TileBase tile)
    {
        foreach (var position in positions)
        {
            PaintSingleTile(tilemap, tile, position);
        }
    }

    /// <summary>
    /// Paint a single tile position.
    /// </summary>
    /// <param name="tilemap">The tilemap to paint</param>
    /// <param name="tile">The tile to use</param>
    /// <param name="position">The position to paint</param>
    private void PaintSingleTile(Tilemap tilemap, TileBase tile, Vector2Int position)
    {
        var tilePosition = tilemap.WorldToCell((Vector3Int)position);
        tilemap.SetTile(tilePosition, tile);
    }

    /// <summary>
    /// Clear the tilemap
    /// </summary>
    public void Clear()
    {
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
    }

    /// <summary>
    /// Paint a single wall tile
    /// </summary>
    /// <param name="position">The position to paint</param>
    public void PaintSingleBasicWall(Vector2Int position)
    {
        PaintSingleTile(wallTilemap, wallTile, position);
    }

    /// <summary>
    /// Pant all the tiles in a room the same tile
    /// </summary>
    /// <param name="floorPositions">List of floor positions in the room</param>
    public void PaintSingleRoom(IEnumerable<Vector2Int> floorPositions)
    {
        // select a random floor tile to paint with
        var floorTile = colourTiles[Random.Range(0, colourTiles.Length)];
        PaintTiles(floorPositions, floorTilemap, floorTile);
    }
}
