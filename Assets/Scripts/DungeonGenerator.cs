using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    /// <summary>
    /// Used to visualize the generated dungeon
    /// </summary>
    public TilemapVisualizer tilemapVisualizer = null;
    /// <summary>
    /// The position to start generation from
    /// </summary>
    [SerializeField]
    protected Vector2Int startPosition = Vector2Int.zero;

    /// <summary>
    /// Parameters for the dungeon generation
    /// </summary>
    [SerializeField]
    protected DungeonLevelSO defaultDungeonParameters;

    /// <summary>
    /// Parameters for random walk algorithm
    /// </summary>
    [SerializeField]
    protected SimpleRandomWalkSO randomWalkParameters;

    /// <summary>
    /// Trigger generation of the dungeon
    /// </summary>
    public void GenerateDungeon()
    {
        tilemapVisualizer.Clear();
        RunProceduralGeneration();
    }

    /// <summary>
    /// Run the procedural generation of the dungeon
    /// </summary>
    protected void RunProceduralGeneration()
    {
        CreateRooms();
    }

    /// <summary>
    /// Create dungeon rooms
    /// </summary>
    private void CreateRooms()
    {
        // generate the bounds for each room
        var roomsList = ProceduralGenerationAlgorithms.BinarySpacePartitioning(
            // space to split
            new BoundsInt(
                (Vector3Int)startPosition,
                new Vector3Int(defaultDungeonParameters.dungeonDimensions.x,
                               defaultDungeonParameters.dungeonDimensions.y,
                               1)),
            // min room dimensions
            defaultDungeonParameters.minRoomDimensions.x,
            defaultDungeonParameters.minRoomDimensions.y
        );

        // initialize the floor positions list
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        // generate the rooms
        List<Vector2Int> roomCenters = new List<Vector2Int>();
        foreach (var room in roomsList)
        {
            roomCenters.Add((Vector2Int)Vector3Int.RoundToInt(room.center));
            // generate the floor positions for the room
            var roomFloor = defaultDungeonParameters.randomWalkRooms ? CreateRandomRoom(room) : CreateSimpleRoom(room);

            // TODO: define special room data logic

            // visualize the room
            tilemapVisualizer.PaintSingleRoom(roomFloor);

            // add the room to the dungeon floor list
            floorPositions.UnionWith(roomFloor);
        }

        // connect rooms with corridors
        HashSet<Vector2Int> corridorList = ConnectRooms(roomCenters);
        if (defaultDungeonParameters.expandCorridors)
            corridorList = IncreaseCorridorBrushByThree(corridorList.ToList()).ToHashSet();
        floorPositions.UnionWith(corridorList);
        // visualize the corridors
        tilemapVisualizer.PaintFloorTiles(corridorList);

        // place walls around the dungeon
        WallGenerator.CreateWalls(floorPositions, tilemapVisualizer);
    }

    /// <summary>
    /// Run the random walk algorithm
    /// </summary>
    /// <param name="startPosition">The position to start generating from</param>
    /// <returns>List of points on the path</returns>
    private HashSet<Vector2Int> RunRandomWalk(Vector2Int startPosition)
    {
        var currentPosition = startPosition;
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        for (int i = 0; i < randomWalkParameters.iterations; i++)
        {
            var path = ProceduralGenerationAlgorithms.SimpleRandomWalk(currentPosition, randomWalkParameters.walkLength);
            // add new path positions to floor positions
            // (ignores duplicate positions)
            floorPositions.UnionWith(path);

            if (randomWalkParameters.startRandomlyEachIteration)
            {
                // select a random position to start the next path from
                currentPosition = floorPositions.ElementAt(Random.Range(0, floorPositions.Count));
            }
            // else: always start from startPosition
        }

        return floorPositions;
    }

    /// <summary>
    /// Create a simple dungeon room
    /// </summary>
    /// <param name="room">Bounds of the room</param>
    /// <returns>List of floor positions inside the room</returns>
    private HashSet<Vector2Int> CreateSimpleRoom(BoundsInt room)
    {
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        // for each position inside the bounds of the room
        foreach (var position in room.allPositionsWithin)
        {
            // apply an offset to the room
            if (position.x < room.min.x + defaultDungeonParameters.roomOffset) continue;
            if (position.y < room.min.y + defaultDungeonParameters.roomOffset) continue;
            if (position.x > room.max.x - defaultDungeonParameters.roomOffset) continue;
            if (position.y > room.max.y - defaultDungeonParameters.roomOffset) continue;

            floorPositions.Add((Vector2Int)position);
        }

        return floorPositions;
    }

    /// <summary>
    /// Create a room with random walk
    /// </summary>
    /// <param name="room">Bounds of the room to create</param>
    /// <returns>List of floor positions inside the room</returns>
    private HashSet<Vector2Int> CreateRandomRoom(BoundsInt room)
    {
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        var roomCenter = Vector3Int.RoundToInt(room.center);
        var randomWalkFloor = RunRandomWalk((Vector2Int)roomCenter);

        foreach (var position in randomWalkFloor)
        {
            // apply an offset to the room
            if (position.x < room.min.x + defaultDungeonParameters.roomOffset) continue;
            if (position.y < room.min.y + defaultDungeonParameters.roomOffset) continue;
            if (position.x > room.max.x - defaultDungeonParameters.roomOffset) continue;
            if (position.y > room.max.y - defaultDungeonParameters.roomOffset) continue;

            floorPositions.Add(position);
        }

        return floorPositions;
    }

    /// <summary>
    /// Connect the rooms with corridors
    /// </summary>
    /// <param name="roomCenters">List of positions marking the center of each room</param>
    /// <returns>List of corridor positions</returns>
    private HashSet<Vector2Int> ConnectRooms(List<Vector2Int> roomCenters)
    {
        HashSet<Vector2Int> corridorPositions = new HashSet<Vector2Int>();
        // pick a random room to start from
        var currentRoomCenter = roomCenters[Random.Range(0, roomCenters.Count)];
        // remove the starting room from the list of rooms to connect
        roomCenters.Remove(currentRoomCenter);

        // while there are still rooms to connect
        while (roomCenters.Count > 0)
        {
            // find the closest room
            Vector2Int closest = FindClosestPointTo(currentRoomCenter, roomCenters);
            roomCenters.Remove(closest);

            // create a corridor connecting the rooms
            HashSet<Vector2Int> newCorridor = CreateCorridor(currentRoomCenter, closest);

            // add the new corridor to the list of corridor positions
            corridorPositions.UnionWith(newCorridor);

            // start next corridor from the closest room
            currentRoomCenter = closest;
        }

        return corridorPositions;
    }

    /// <summary>
    /// Create a corridor between two points
    /// </summary>
    /// <param name="startPosition">The position to start from</param>
    /// <param name="destination">The endpoint of the corridor</param>
    /// <returns>List of points in the corridor</returns>
    private HashSet<Vector2Int> CreateCorridor(Vector2Int startPosition, Vector2Int destination)
    {
        HashSet<Vector2Int> corridor = new HashSet<Vector2Int>();
        var currentPosition = startPosition;
        corridor.Add(startPosition);

        // while current position is not vertically alligned with the destination
        while (currentPosition.y != destination.y)
        {
            if (destination.y > currentPosition.y)
                currentPosition += Vector2Int.up;
            else if (destination.y < currentPosition.y)
                currentPosition += Vector2Int.down;
            corridor.Add(currentPosition);
        }

        // while current position is not horizontally alligned with the destination
        while (currentPosition.x != destination.x)
        {
            if (destination.x > currentPosition.x)
                currentPosition += Vector2Int.right;
            else if (destination.x < currentPosition.x)
                currentPosition += Vector2Int.left;
            corridor.Add(currentPosition);
        }

        return corridor;
    }

    /// <summary>
    /// Find the closest point from a list of possible points
    /// </summary>
    /// <param name="startPosition">The position to search from</param>
    /// <param name="listOfPositions">List of possible points to choose from</param>
    /// <returns></returns>
    private Vector2Int FindClosestPointTo(Vector2Int startPosition, List<Vector2Int> listOfPositions)
    {
        Vector2Int closest = Vector2Int.zero;
        float distance = float.MaxValue;

        foreach (var position in listOfPositions)
        {
            float currentDistance = Vector2.Distance(position, startPosition);
            if (currentDistance < distance)
            {
                distance = currentDistance;
                closest = position;
            }
        }

        return closest;
    }

    /// <summary>
    /// Expand the corridor with a 3x3 "brush"
    /// </summary>
    /// <param name="corridor">Corridor path to expand</param>
    /// <returns>New list of corridor positions</returns>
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
}
