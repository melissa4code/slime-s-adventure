using UnityEngine;

public abstract class AbstractDungeonGenerator : MonoBehaviour
{
    /// <summary>
    /// Used to visualize the generated dungeon
    /// </summary>
    [SerializeField]
    protected TilemapVisualizer tilemapVisualizer = null;
    /// <summary>
    /// The position to start generation from
    /// </summary>
    [SerializeField]
    protected Vector2Int startPosition = Vector2Int.zero;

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
    protected abstract void RunProceduralGeneration();
}
