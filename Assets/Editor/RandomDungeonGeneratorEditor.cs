using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AbstractDungeonGenerator), true)]
public class RandomDungeonGeneratorEditor : Editor
{
    AbstractDungeonGenerator generator;

    void Awake()
    {
        generator = (AbstractDungeonGenerator)target;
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
    }
}
