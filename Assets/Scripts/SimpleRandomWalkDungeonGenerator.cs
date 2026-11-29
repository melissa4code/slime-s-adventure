using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SimpleRandomWalkDungeonGenerator : AbstractDungeonGenerator
{
    [SerializeField]
    protected SimpleRandomWalkSO randomWalkSO;

    protected override void RunProceduralGeneration()
    {
        HashSet<Vector2Int> floorPositions = RunRandomWalk(randomWalkSO, startPosition);
        tilemapVisualizer.Clear();
        tilemapVisualizer.PaintFloorTiles(floorPositions);
        WallGenerator.CreateWalls(floorPositions, tilemapVisualizer);
    }

    /// <summary>
    /// Run the random walk algorithm
    /// </summary>
    /// <param name="randomWalkSO">Scriptable object with random walk parameters</param>
    /// <param name="startPosition">The position to start generation from</param>
    /// <returns>HashSet<Vector2Int> floorPositions</returns>
    protected HashSet<Vector2Int> RunRandomWalk(SimpleRandomWalkSO randomWalkSO, Vector2Int startPosition)
    {
        var currentPosition = startPosition;
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        for (int i = 0; i < randomWalkSO.iterations; i++)
        {
            var path = ProceduralGenerationAlgorithms.SimpleRandomWalk(currentPosition, randomWalkSO.walkLength);
            // add new path positions to floor positions
            // (ignores duplicate positions)
            floorPositions.UnionWith(path);

            if (randomWalkSO.startRandomlyEachIteration)
            {
                currentPosition = floorPositions.ElementAt(Random.Range(0, floorPositions.Count));
            }
            // else: always start from startPosition
        }

        return floorPositions;
    }
}
