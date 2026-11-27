using UnityEngine;

[CreateAssetMenu(fileName = "AttackSettings", menuName = "Scriptable Objects/AttackSettings")]
public class AttackSettings : ScriptableObject
{
    public float validateDistanceIntervalSec = 0.1f;
    public float minAttackDistance = 2;
}
