using System;
using UnityEngine;
using UnityEngine.Events;

public class SpawnerTower : MonoBehaviour
{
    public GameObject prefabTowerArrow;
    public GameObject prefabTowerBullet;
    public Vector3 spawnPosition;
    public EventQueue eventQueue;
    public RelationTable relationTable;

    public void Spawn(TowerType towerType)
    {
        GameObject targetPrefab;
        switch (towerType)
        {
            case TowerType.Arrow: targetPrefab = prefabTowerArrow;
                break;
            case TowerType.Bullet: targetPrefab = prefabTowerBullet; 
                break;
            default: throw new NotImplementedException();
        }
        AttackAbility tower = Instantiate(targetPrefab, spawnPosition, Quaternion.identity).GetComponent<AttackAbility>();
        tower.eventQueue = eventQueue;
        tower.relationTable = relationTable;
    }

    [Serializable]
    public enum TowerType
    {
        Bullet,
        Arrow
    }
}
