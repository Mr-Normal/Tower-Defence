using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Linq.Expressions;

[RequireComponent(typeof(SpawnerTower))]
public class SpawnPositionController : MonoBehaviour
{
    [SerializeField] private InputActionReference inputPoint;
    private SpawnerTower spawnerTower;
    private void Awake()
    {
        spawnerTower = GetComponent<SpawnerTower>();
    }
    public void FixSpawnPositionOnMousePosition()
    {
        try
        {
            spawnerTower.spawnPosition = ConvertToWorldPosition(inputPoint.action.ReadValue<Vector2>());
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Не получилось найти точку: {e.Message}");
        }
    }

    private Vector3 ConvertToWorldPosition(Vector2 screenPosition)
    {
        RaycastHit hit;
        if(Physics.Raycast(Camera.main.ScreenPointToRay(screenPosition), out hit))
        {
            return hit.point;
        }
        throw new NotImplementedException("Не найдена точка пересечения, необходимая для поиска позиции");
    }
}
