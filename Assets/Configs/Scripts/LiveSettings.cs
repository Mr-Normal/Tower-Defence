using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "LiveSettings", menuName = "Scriptable Objects/LiveSettings")]
public class LiveSettings : ScriptableObject
{
    public int maxHP = 10;
    public float secondsToClearDeadBody = 1;
}
