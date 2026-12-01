using System;
using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator
{
    /// <summary>
    /// Locate and visualize walls for the dungeon
    /// </summary>
    /// <param name="floorPositions">List of floor positions</param>
    /// <param name="tilemapVisualizer">Reference to the tilemap visualizer</param>
    public static void CreateWalls(HashSet<Vector2Int> floorPositions, TilemapVisualizer tilemapVisualizer)
    {
        // locate the wall positions
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2D.cardinalDirectionsList);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2D.diagonalDirectionsList);
        // paint the walls onto the map
        foreach (var position in basicWallPositions)
        {
            tilemapVisualizer.PaintSingleBasicWall(position);
        }
        foreach (var position in cornerWallPositions)
        {
            tilemapVisualizer.PaintSingleBasicWall(position);
        }
    }

    /// <summary>
    /// Check for wall positions in specified directions
    /// </summary>
    /// <param name="floorPositions">List of positions of floor tiles</param>
    /// <param name="directionsList">List of directions to check</param>
    /// <returns>List of wall positions</returns>
    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionsList)
    {
        HashSet<Vector2Int> wallPositions = new HashSet<Vector2Int>();

        // for each position in the floor
        foreach (var position in floorPositions)
        {
            // check in each direction
            foreach (var direction in directionsList)
            {
                var neighbourPosition = position + direction;
                // if neighbouring position is not in the floor positions list then add to wall positions
                if (!floorPositions.Contains(neighbourPosition))
                {
                    wallPositions.Add(neighbourPosition);
                }
            }
        }

        return wallPositions;
    }
}
