using UnityEngine;

[CreateAssetMenu(fileName = "DungeonLevelParameters_", menuName = "Scriptable Objects/DungeonLevelData")]
public class DungeonLevelSO : ScriptableObject
{
    /// <summary>
    /// Minimum dimensions of a room
    /// </summary>
    public Vector2Int minRoomDimensions = new Vector2Int(4, 4);
    /// <summary>
    /// Dimensions of the dungeon space
    /// </summary>
    public Vector2Int dungeonDimensions = new Vector2Int(20, 20);
    /// <summary>
    /// Offset to apply to the room
    /// </summary>
    [Range(0, 10)]
    public int roomOffset = 1;
    /// <summary>
    /// Should generate rooms using random walk
    /// </summary>
    public bool randomWalkRooms = false;
    /// <summary>
    /// Should increase the size of the corridors
    /// </summary>
    public bool expandCorridors = false;
}
