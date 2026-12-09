using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DungeonGenerator))]
public class RandomDungeonGeneratorEditor : Editor
{
    DungeonGenerator generator;

    void Awake()
    {
        generator = (DungeonGenerator)target;
    }

    public override void OnInspectorGUI()
    {
        // display base GUI
        base.OnInspectorGUI();

        // if custom button is pressed
        if (GUILayout.Button("Test Dungeon Generation"))
        {
            generator.GenerateDungeon();
        }
        // if custom button is pressed
        if (GUILayout.Button("Clear Tilemap"))
        {
            generator.tilemapVisualizer.Clear();
        }
    }
}
