using UnityEngine;

[CreateAssetMenu(fileName = "MoveSettings", menuName = "Scriptable Objects/MoveSettings")]
public class MoveSettings : ScriptableObject
{
    public float maxDistanceToTarget = 1;
    public float speed = 1;
    public float angularSpeed = 1;

}
