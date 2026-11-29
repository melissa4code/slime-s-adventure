using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CorridorFirstDungeonGenerator : SimpleRandomWalkDungeonGenerator
{
    [SerializeField]
    // the length of the corridor
    private int corridorLength = 14;
    [SerializeField]
    // the number of corridors
    private int corridorCount = 5;
    [SerializeField]
    [Range(0.1f, 1)]
    private float roomPercent = 0.8f;

    protected override void RunProceduralGeneration()
    {
        CorridorFirstGeneration();
    }

    /// <summary>
    /// Generate a dungeon by generating the corridors first.
    /// Then generating rooms at the intersection between corridors.
    /// </summary>
    private void CorridorFirstGeneration()
    {
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();
        HashSet<Vector2Int> potentialRoomPositions = new HashSet<Vector2Int>();

        // Generate the corridors
        List<List<Vector2Int>> corridors = CreateCorridors(floorPositions, potentialRoomPositions);
        // find dead ends
        List<Vector2Int> deadEnds = FindAllDeadEnds(floorPositions);

        // Generate the rooms
        HashSet<Vector2Int> roomPositions = CreateRooms(potentialRoomPositions);

        CreateRoomsAtDeadEnds(deadEnds, roomPositions);

        floorPositions.UnionWith(roomPositions);

        // widen corridors after generating rooms
        for (int i = 0; i < corridors.Count; i++)
        {
            // var corridor = IncreaseCorridorSizeByOne(corridors[i]);
            var corridor = IncreaseCorridorBrushByThree(corridors[i]);
            floorPositions.UnionWith(corridor);
        }

        // visualize the map
        tilemapVisualizer.PaintFloorTiles(floorPositions);
        WallGenerator.CreateWalls(floorPositions, tilemapVisualizer);
    }

    private IEnumerable<Vector2Int> IncreaseCorridorBrushByThree(List<Vector2Int> corridor)
    {
        List<Vector2Int> newCorridor = new List<Vector2Int>();
        for (int i = 1; i < corridor.Count; i++)
        {
            for (int x = -1; x < 2; x++)
            {
                for (int y = -1; y < 2; y++)
                {
                    // add tiles in a 3x3 grid around the existing tile
                    newCorridor.Add(corridor[i - 1] + new Vector2Int(x, y));
                }
            }
        }
        return newCorridor;
    }

    private List<Vector2Int> IncreaseCorridorSizeByOne(List<Vector2Int> corridor)
    {
        List<Vector2Int> newCorridor = new List<Vector2Int>();
        Vector2Int previousDirection = Vector2Int.zero;
        for (int i = 1; i < corridor.Count; i++)
        {
            Vector2Int directionFromCell = corridor[i] - corridor[i - 1];
            if (previousDirection != Vector2Int.zero && directionFromCell != previousDirection)
            {
                // handle corner
                for (int x = -1; x < 2; x++)
                {
                    for (int y = -1; y < 2; y++)
                    {
                        newCorridor.Add(corridor[i - 1] + new Vector2Int(x, y));
                    }
                }
                previousDirection = directionFromCell;
            }
            else
            {
                // add a single cell in the direction + 90 degrees
                Vector2Int newCorridorTileOffset = GetDirectionRightFrom(directionFromCell);
                newCorridor.Add(corridor[i - 1]);
                newCorridor.Add(corridor[i - 1] + newCorridorTileOffset);
            }
        }

        return newCorridor;
    }

    private Vector2Int GetDirectionRightFrom(Vector2Int direction)
    {
        if (direction == Vector2Int.up)
        {
            return Vector2Int.right;
        }
        if (direction == Vector2Int.right)
        {
            return Vector2Int.down;
        }
        if (direction == Vector2Int.down)
        {
            return Vector2Int.left;
        }
        if (direction == Vector2Int.left)
        {
            return Vector2Int.up;
        }
        return Vector2Int.zero;
    }

    /// <summary>
    /// Create a room at a dead end
    /// </summary>
    /// <param name="deadEnds">list of dead end positions</param>
    /// <param name="roomPositions">list of generated room positions</param>
    private void CreateRoomsAtDeadEnds(List<Vector2Int> deadEnds, HashSet<Vector2Int> roomPositions)
    {
        foreach (var position in deadEnds)
        {
            // if dead end is not in the generated rooms
            if (!roomPositions.Contains(position))
            {
                var roomFloor = RunRandomWalk(randomWalkSO, position);
                roomPositions.UnionWith(roomFloor);
            }
        }
    }

    /// <summary>
    /// Find all the corridor dead ends
    /// </summary>
    /// <param name="floorPositions">List of floor positions to search through</param>
    /// <returns></returns>
    private List<Vector2Int> FindAllDeadEnds(HashSet<Vector2Int> floorPositions)
    {
        List<Vector2Int> deadEnds = new List<Vector2Int>();

        foreach (var position in floorPositions)
        {
            int neighbourCount = 0;
            foreach (var direction in Direction2D.cardinalDirectionsList)
            {
                if (floorPositions.Contains(position + direction))
                {
                    neighbourCount++;
                }
            }

            // if there is only one neighbour - dead end!
            if (neighbourCount == 1)
            {
                deadEnds.Add(position);
            }
        }

        return deadEnds;
    }

    /// <summary>
    /// Genrates rooms at the ends of corridors
    /// </summary>
    /// <param name="potentialRoomPositions">List of potential room start positions</param>
    /// <returns></returns>
    private HashSet<Vector2Int> CreateRooms(HashSet<Vector2Int> potentialRoomPositions)
    {
        HashSet<Vector2Int> roomPositions = new HashSet<Vector2Int>();
        int roomToCreateCount = Mathf.RoundToInt(potentialRoomPositions.Count * roomPercent);

        // Randomize the potential positions list, then take room percent of the positions to create a list of rooms to create
        List<Vector2Int> roomToCreate = potentialRoomPositions.OrderBy(x => Guid.NewGuid()).Take(roomToCreateCount).ToList();

        foreach (var roomStartPosition in roomToCreate)
        {
            // generate a room at each position
            var roomFloor = RunRandomWalk(randomWalkSO, roomStartPosition);
            roomPositions.UnionWith(roomFloor);
        }

        return roomPositions;
    }

    /// <summary>
    /// Create corridors
    /// </summary>
    /// <param name="floorPositions">List of floor positions</param>
    /// <param name="potentialRoomPositions">List of potential room positions</param>
    /// <returns>List of corridors created</returns>
    private List<List<Vector2Int>> CreateCorridors(HashSet<Vector2Int> floorPositions, HashSet<Vector2Int> potentialRoomPositions)
    {
        var currentPosition = startPosition;
        potentialRoomPositions.Add(currentPosition);
        List<List<Vector2Int>> corridors = new List<List<Vector2Int>>();

        for (int i = 0; i < corridorCount; i++)
        {
            var corridor = ProceduralGenerationAlgorithms.RandomWalkCorridor(currentPosition, corridorLength);
            corridors.Add(corridor);
            // get position of the end of the corridor
            currentPosition = corridor[corridor.Count - 1];
            // add end of corridor to potential room positions
            potentialRoomPositions.Add(currentPosition);
            // add corridor to floor positions
            floorPositions.UnionWith(corridor);
        }

        return corridors;
    }
}
