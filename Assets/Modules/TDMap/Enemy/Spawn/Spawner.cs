using System.Collections.Generic;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    private int spawnCount;
    private int killed;
    public int spawnCountMax = 100;
    public float spawnTimeSeconds = 0.4f;
    private Timer timerToNextSpawn;
    public GameObject spawnPrefab;
    public Transform target;
    public EventQueue eventQueue;
    public RelationTable relationTable;
    public SpawnPerimeter perimeter;
    public UnityEvent onAllDespawned;
    private bool isOnDespawnCalledOnce;
    private ExposedProperty waveDeadCount;
    private ExposedProperty waveEnemyMax;
    public UnityEvent onEnemyDead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveDeadCount = ExposedProperty.GetOrCreate<int>("waveDeadCount");
        waveEnemyMax = ExposedProperty.GetOrCreate<int>("waveEnemyMax");
        Restart();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerToNextSpawn.IsFinished)
        {
            if (!IsLimitReached())
            {
                Spawn(PickRandomPosition());
                timerToNextSpawn.Start();
                spawnCount++;
            }
        }
        if (IsAllDespawned && !isOnDespawnCalledOnce)
        {
            onAllDespawned.Invoke();
            isOnDespawnCalledOnce = true;
        }
    }

    private bool IsLimitReached()
    {
        return spawnCount >= spawnCountMax;
    }

    private Vector3 PickRandomPosition()
    {
        return perimeter.GetRndPosition();
    }

    private void Spawn(Vector3 position)
    {
        GameObject unit = Instantiate(spawnPrefab, position, Quaternion.identity);
        MoveAbility moveAbility = unit.GetComponent<MoveAbility>();
        AttackAbility attackAbility = unit.GetComponent<AttackAbility>();
        Vulnerable vulnerable = unit.GetComponent<Vulnerable>();
        moveAbility.target = target;
        attackAbility.eventQueue = eventQueue;
        attackAbility.relationTable = relationTable;
        vulnerable.onDie.AddListener(OnKill);
        vulnerable.onDie.AddListener(onEnemyDead.Invoke);
    }

    private void OnKill()
    {
        killed++;
        waveDeadCount.Set(killed);
    }

    public bool IsAllDespawned
    {
        get { return killed == spawnCountMax && IsLimitReached(); }
        
    }

    public void Restart()
    {
        spawnCount = 0;
        killed = 0;
        isOnDespawnCalledOnce = false;
        timerToNextSpawn = new Timer(spawnTimeSeconds);
        timerToNextSpawn.Start();
        waveEnemyMax.Set(spawnCountMax);
    }
}
