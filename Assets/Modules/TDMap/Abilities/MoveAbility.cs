using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(NavMeshAgent))]
public class MoveAbility : MonoBehaviour
{
    private NavMeshAgent meshAgent;
    public Transform target;
    public MoveSettings settings;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        meshAgent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        RefreshDestinationPoint();
        transform.LookAt (target);
        meshAgent.speed = settings.speed;
        meshAgent.angularSpeed = settings.angularSpeed;
    }

    private void RefreshDestinationPoint()
    {
        if(target == null)
        {
            target = transform;
        }
        Vector3 distance = target.position - transform.position;
        meshAgent.destination = target.position - distance.normalized * settings.maxDistanceToTarget;
    }
}
