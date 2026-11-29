using UnityEngine;

public abstract class AbstractDungeonGenerator : MonoBehaviour
{
    [SerializeField]
    protected TilemapVisualizer tilemapVisualizer = null;
    [SerializeField]
    // position to start generation from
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
