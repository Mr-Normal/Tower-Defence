using UnityEngine;
using UnityEngine.Events;

public class Homing : MonoBehaviour
{
    public Transform target;
    public float speed = 1;
    public float minDistanceToTarget = 0.2f;
    public GameObject spawnPrefabOnHit;
    private Vector3 lastTargetPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.LookAt(target);
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            lastTargetPosition = target.position;
        }
        Vector3 distance = TakeDistance();
        MoveToTarget(distance);
        if(distance.magnitude <= minDistanceToTarget)
        {
            Instantiate(spawnPrefabOnHit, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void MoveToTarget(Vector3 distance)
    {
        transform.position += distance.normalized * Mathf.Min(speed * Time.deltaTime, distance.magnitude);
    }

    private Vector3 TakeDistance()
    {
        return lastTargetPosition - transform.position;
    }
}
