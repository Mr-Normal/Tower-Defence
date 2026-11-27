using Unity.VisualScripting;
using UnityEngine;

public class EffectSpawner : MonoBehaviour
{
    public static EffectSpawner singleton;
    public GameObject bulletHit;
    public GameObject boomHit;

    public void SpawnBulletHit(Transform target)
    {
        Spawn(target, bulletHit);
    }

    public void SpawnHitBoom(Transform target)
    {
        Spawn(target, boomHit);
    }

    public void Spawn(Transform target, GameObject prefab)
    {
        Instantiate(prefab, target.position, Quaternion.identity);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (singleton != null) {
            Destroy(this);
        }
        singleton = this;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
