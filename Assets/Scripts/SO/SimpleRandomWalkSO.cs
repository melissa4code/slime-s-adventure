using UnityEngine;

[CreateAssetMenu(fileName = "SimpleRandomWalkParameters_", menuName = "Scriptable Objects/SimpleRandomWalkData")]
public class SimpleRandomWalkSO : ScriptableObject
{
    /// <summary>
    /// Number of times to run the algorithm
    /// </summary>
    public int iterations = 10;
    /// <summary>
    /// Length of path to walk
    /// </summary>
    public int walkLength = 10;
    public bool startRandomlyEachIteration = true;
}
