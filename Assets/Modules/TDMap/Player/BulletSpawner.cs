using UnityEngine;

[RequireComponent (typeof(AttackAbility))]
public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform spawnPositon;
    private AttackAbility attackAbility;
    private void Awake()
    {
        attackAbility = GetComponent<AttackAbility> ();
    }

    public void SpawnBullet()
    {
        Transform target = attackAbility.GetLastTarget();
        Homing homing = Instantiate(bulletPrefab, spawnPositon.position, Quaternion.identity).GetComponent<Homing>();
        homing.target = target;
    }
}
