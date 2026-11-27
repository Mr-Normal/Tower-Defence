using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(SpawnerTower))]
public class BuildingPositionValidator : MonoBehaviour
{
    public float minDistance = 1;
    public UnityEvent onBuildingCheckSuccess;
    public UnityEvent onBuildingCheckFailed;
    private SpawnerTower spawnerTower;

    private void Awake()
    {
        spawnerTower = GetComponent<SpawnerTower>();
    }

    public void CheckSpawnerTowerPosition()
    {
        CheckBuildingPosition(spawnerTower.spawnPosition);
    }

    public void CheckBuildingPosition(Vector3 position)
    {
        if (!IsAnyBuilding(position, minDistance))
        {
            onBuildingCheckSuccess.Invoke();
        }
        else
        {
            onBuildingCheckFailed.Invoke();
        }
    }

    private bool IsAnyBuilding(Vector3 point, float distance)
    {
        Collider[] colliders = Physics.OverlapSphere(point, distance, 1 << LayerMask.NameToLayer("Building"));
        return colliders.Length > 0;
    }
}
