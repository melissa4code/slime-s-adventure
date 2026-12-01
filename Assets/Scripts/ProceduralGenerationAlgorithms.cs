using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Methods for procedurally generating dungeons from @SunnyValleyStudio on YouTube.
/// </summary>
public static class ProceduralGenerationAlgorithms
{
    /// <summary>
    /// Simple random walk algorithm to generate using a path
    /// </summary>
    /// <param name="startPosition">The position to start walking from</param>
    /// <param name="walkLength">How many steps to take</param>
    /// <returns>List of positions on the path</returns>
    public static HashSet<Vector2Int> SimpleRandomWalk(Vector2Int startPosition, int walkLength)
    {
        // initialize the path with the start position
        HashSet<Vector2Int> path = new HashSet<Vector2Int>
        {
            startPosition
        };
        var previousPosition = startPosition;

        // for the walk length
        for (int i = 0; i < walkLength; i++)
        {
            // pick a random new position
            var newPosition = previousPosition + Direction2D.getRandomCardinalDirection();
            // add new position to path
            path.Add(newPosition);
            previousPosition = newPosition;
        }

        return path;
    }

    /// <summary>
    /// Generate a corridor using random walk
    /// </summary>
    /// <param name="startPosition">The position to start from</param>
    /// <param name="corridorLength">The length of the corridor to generate</param>
    /// <returns>List of positions in the corridor</returns>
    public static List<Vector2Int> RandomWalkCorridor(Vector2Int startPosition, int corridorLength)
    {
        List<Vector2Int> path = new List<Vector2Int>
        {
            startPosition
        };
        // choose a random direction to travel in
        var direction = Direction2D.getRandomCardinalDirection();
        var currentPosition = startPosition;

        // take corridorLength steps in the random direction
        for (int i = 0; i < corridorLength; i++)
        {
            currentPosition += direction;
            path.Add(currentPosition);
        }

        return path;
    }

    /// <summary>
    /// Split the space into rooms with a minimum width and height value.
    /// </summary>
    /// <param name="spaceToSplit">Bounds of the space to split</param>
    /// <param name="minWidth">The minimum width of each room</param>
    /// <param name="minHeight">The minimum height of each room</param>
    /// <returns>List of BoundsInt for each room</returns>
    public static List<BoundsInt> BinarySpacePartitioning(BoundsInt spaceToSplit, int minWidth, int minHeight)
    {
        Queue<BoundsInt> roomsQueue = new Queue<BoundsInt>();
        List<BoundsInt> roomsList = new List<BoundsInt>();
        roomsQueue.Enqueue(spaceToSplit);

        // while there are rooms in the queue
        while (roomsQueue.Count > 0)
        {
            // pop a room out of the queue
            var room = roomsQueue.Dequeue();

            // ignore a room that is too small
            if (room.size.y >= minHeight && room.size.x >= minWidth)
            {
                if (Random.value < 0.5)
                {
                    // prefer split horizontally
                    if (room.size.y >= minHeight * 2)
                    {
                        SplitHorizontally(room, minHeight, roomsQueue);
                    }
                    else if (room.size.x >= minWidth * 2)
                    {
                        SplitVertically(room, minWidth, roomsQueue);
                    }
                    else
                    {
                        // cannot split the room
                        roomsList.Add(room);
                    }
                }
                else
                {
                    // prefer split vertically
                    if (room.size.x >= minWidth * 2)
                    {
                        SplitVertically(room, minWidth, roomsQueue);
                    }
                    else if (room.size.y >= minHeight * 2)
                    {
                        SplitHorizontally(room, minHeight, roomsQueue);
                    }
                    else
                    {
                        // cannot split the room
                        roomsList.Add(room);
                    }
                }
            }
        }

        return roomsList;
    }

    /// <summary>
    /// Split the room horizontally
    /// </summary>
    /// <param name="room">Bounds of the room to split</param>
    /// <param name="minHeight">The minimum height of a room</param>
    /// <param name="roomsQueue">The queue of rooms to split</param>
    private static void SplitHorizontally(BoundsInt room, int minHeight, Queue<BoundsInt> roomsQueue)
    {
        var ySplit = Random.Range(1, room.size.y); // (minHeight, room.size.y - minHeight);
        BoundsInt room1 = new BoundsInt(room.min, new Vector3Int(room.size.x, ySplit, room.size.z));
        BoundsInt room2 = new BoundsInt(
            // new min
            new Vector3Int(room.min.x, room.min.y + ySplit, room.min.z),
            // new size
            new Vector3Int(room.size.x, room.size.y - ySplit, room.size.z));

        // add the new rooms to the queue of rooms to split
        roomsQueue.Enqueue(room1);
        roomsQueue.Enqueue(room2);
    }

    /// <summary>
    /// Split the room vertically
    /// </summary>
    /// <param name="room">Bounds of the room to split</param>
    /// <param name="minWidth">The minimum width of a room</param>
    /// <param name="roomsQueue">The queue of rooms to split</param>
    private static void SplitVertically(BoundsInt room, int minWidth, Queue<BoundsInt> roomsQueue)
    {
        var xSplit = Random.Range(1, room.size.x); // (minWidth, room.size.y - minWidth);
        BoundsInt room1 = new BoundsInt(room.min, new Vector3Int(xSplit, room.size.y, room.size.z));
        BoundsInt room2 = new BoundsInt(
            // new min
            new Vector3Int(room.min.x + xSplit, room.min.y, room.min.z),
            // new size
            new Vector3Int(room.size.x - xSplit, room.size.y, room.size.z));

        // add the new rooms to the queue of rooms to split
        roomsQueue.Enqueue(room1);
        roomsQueue.Enqueue(room2);
    }
}

/// <summary>
/// Helper class for managing directions
/// </summary>
public static class Direction2D
{
    /// <summary>
    /// List of cardinal directions as Vector2Int
    /// </summary>
    public static List<Vector2Int> cardinalDirectionsList = new List<Vector2Int>
    {
        Vector2Int.up,
        Vector2Int.right,
        Vector2Int.down,
        Vector2Int.left
    };

    /// <summary>
    /// List of diagonal directions as Vector2Int
    /// </summary>
    public static List<Vector2Int> diagonalDirectionsList = new List<Vector2Int>
    {
        Vector2Int.up + Vector2Int.right,
        Vector2Int.down + Vector2Int.right,
        Vector2Int.down + Vector2Int.left,
        Vector2Int.up + Vector2Int.left
    };

    /// <summary>
    /// Get a random direction.
    /// </summary>
    /// <returns>Vector2Int direction</returns>
    public static Vector2Int getRandomCardinalDirection()
    {
        return cardinalDirectionsList[Random.Range(0, cardinalDirectionsList.Count)];
    }
}
