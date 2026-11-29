using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RoomFirstDungeonGenerator : SimpleRandomWalkDungeonGenerator
{
    [SerializeField]
    private int minRoomWidth = 4, minRoomHeight = 4;
    [SerializeField]
    private int dungeonWidth = 20, dungeonHeight = 20;
    [SerializeField]
    [Range(0, 10)]
    private int roomOffset = 1;
    [SerializeField]
    private bool randomWalkRooms = false;

    protected override void RunProceduralGeneration()
    {
        CreateRooms();
    }

    private void CreateRooms()
    {
        var roomsList = ProceduralGenerationAlgorithms.BinarySpacePartitioning(
            // space to split
            new BoundsInt((Vector3Int)startPosition, new Vector3Int(dungeonWidth, dungeonHeight, 1)),
            // min room dimensions
            minRoomWidth, minRoomHeight);

        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();
        // floorPositions = CreateSimpleRooms(roomsList);

        // paint each room separately
        List<Vector2Int> roomCenters = new List<Vector2Int>();
        foreach (var room in roomsList)
        {
            roomCenters.Add((Vector2Int)Vector3Int.RoundToInt(room.center));
            var roomFloor = randomWalkRooms ? CreateRandomRoom(room) : CreateSimpleRoom(room);

            tilemapVisualizer.PaintSingleRoom(roomFloor);
            floorPositions.UnionWith(roomFloor);
        }

        HashSet<Vector2Int> corridors = ConnectRooms(roomCenters);
        floorPositions.UnionWith(corridors);

        tilemapVisualizer.PaintFloorTiles(corridors);
        WallGenerator.CreateWalls(floorPositions, tilemapVisualizer);
    }

    private HashSet<Vector2Int> CreateRandomRoom(BoundsInt room)
    {
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        var roomCenter = Vector3Int.RoundToInt(room.center);
        var randomWalkFloor = RunRandomWalk(randomWalkSO, (Vector2Int)roomCenter);

        foreach (var position in randomWalkFloor)
        {
            // apply offset
            if (position.x < room.min.x + roomOffset) continue;
            if (position.y < room.min.y + roomOffset) continue;
            if (position.x > room.max.x - roomOffset) continue;
            if (position.y > room.max.y - roomOffset) continue;

            floorPositions.Add(position);
        }

        return floorPositions;
    }

    private HashSet<Vector2Int> CreateSimpleRoom(BoundsInt room)
    {
        HashSet<Vector2Int> floorPositions = new HashSet<Vector2Int>();

        // for each position in the bounds
        foreach (var position in room.allPositionsWithin)
        {
            // apply offset
            if (position.x < room.min.x + roomOffset) continue;
            if (position.y < room.min.y + roomOffset) continue;
            if (position.x > room.max.x - roomOffset) continue;
            if (position.y > room.max.y - roomOffset) continue;

            floorPositions.Add((Vector2Int)position);
        }

        return floorPositions;
    }

    private HashSet<Vector2Int> ConnectRooms(List<Vector2Int> roomCenters)
    {
        HashSet<Vector2Int> corridors = new HashSet<Vector2Int>();
        var currentRoomCenter = roomCenters[Random.Range(0, roomCenters.Count)];
        roomCenters.Remove(currentRoomCenter);

        while (roomCenters.Count > 0)
        {
            Vector2Int closest = FindClosestPointTo(currentRoomCenter, roomCenters);
            roomCenters.Remove(closest);
            HashSet<Vector2Int> newCorridor = CreateCorridor(currentRoomCenter, closest);
            currentRoomCenter = closest;
            corridors.UnionWith(newCorridor);
        }

        return corridors;
    }

    private HashSet<Vector2Int> CreateCorridor(Vector2Int startPosition, Vector2Int destination)
    {
        HashSet<Vector2Int> corridor = new HashSet<Vector2Int>();
        var position = startPosition;
        corridor.Add(position);

        // TODO: randomize up/down vs left/right first
        while (position.y != destination.y)
        {
            if (destination.y > position.y)
            {
                position += Vector2Int.up;
            }
            else if (destination.y < position.y)
            {
                position += Vector2Int.down;
            }
            corridor.Add(position);
        }

        while (position.x != destination.x)
        {
            if (destination.x > position.x)
            {
                position += Vector2Int.right;
            }
            else if (destination.x < position.x)
            {
                position += Vector2Int.left;
            }
            corridor.Add(position);
        }

        return corridor;
    }

    private Vector2Int FindClosestPointTo(Vector2Int point, List<Vector2Int> listOfPoints)
    {
        Vector2Int closest = Vector2Int.zero;
        float distance = float.MaxValue;

        foreach (var position in listOfPoints)
        {
            float currentDistance = Vector2.Distance(position, point);
            if (currentDistance < distance)
            {
                distance = currentDistance;
                closest = position;
            }
        }

        return closest;
    }
}
