using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Level))]
[RequireComponent(typeof(TargetArea))]
[RequireComponent(typeof(FactionSignature))]
public class AttackAbility : MonoBehaviour
{
    private Timer attackCooldown;
    private Timer validateDistanceCooldown;
    public EventQueue eventQueue;
    private EventQueue.TimeEvent attackEvent;
    private EventQueue.TimeEvent validateDistanceEvent;
    private TargetArea targetArea;
    public RelationTable relationTable;
    private FactionSignature factionSignature;
    public UnityEvent onAttack;
    private Transform lastTarget;
    [SerializeField] private AttackSettings attackSettings;
    [SerializeField] private FunctionSettings functionDmg;
    [SerializeField] private FunctionSettings functionAttackPerSec;
    [SerializeField] private Level levelDmg;
    [SerializeField] private Level levelAttackPerSec;
    private bool isStartedOnce = false;

    protected virtual void Awake()
    {
    }
    private void Start()
    {
        attackCooldown = new Timer(1 / AttackPerSecond);
        validateDistanceCooldown = new Timer(ValidateDistanceIntervalSec);
        targetArea = GetComponent<TargetArea>();
        factionSignature = GetComponent<FactionSignature>();
        isStartedOnce = true;
        OnValidateDistance();
    }
    private void OnEnable()
    {
        if (isStartedOnce)
        {
            OnValidateDistance();
        }
    }
    private void OnDisable()
    {
        eventQueue.Remove(attackEvent);
        eventQueue.Remove(validateDistanceEvent);
    }

    private void TryAttack(Vulnerable validTarget)
    {
        if(validTarget == null) {  return; }
        if (attackCooldown.IsFinished)
        {
            Debug.Log("Attack " + gameObject.name + " -> " + validTarget.name + ", damage: " + Damage);
            validTarget.TakeDamage((int)Damage);
            lastTarget = validTarget.transform;
            attackCooldown.Start();
            onAttack.Invoke();
        }
    }

    internal virtual float Damage
    {
        get { return functionDmg.Value(levelDmg.Value); }
    }

    internal virtual float ValidateDistanceIntervalSec
    {
        get { return attackSettings.validateDistanceIntervalSec; }
    }

    internal virtual float AttackPerSecond
    {
        get { return functionAttackPerSec.Value(levelAttackPerSec.Value); }
    }

    internal virtual float MinAttackDistance
    {
        get { return attackSettings.minAttackDistance; }
    }

    public Transform GetLastTarget()
    {
        return lastTarget;
    }

    void OnHitInvoked()
    {
        attackEvent = null;
        if (IsValidDistance())
        {
            TryAttack(FindClosestEnemy());
            attackEvent = eventQueue.Add(new Timer(attackCooldown), OnHitInvoked);
        }
        else
        {
            OnValidateDistance();
        }
    }

    void OnValidateDistance()
    {
        validateDistanceCooldown.Start();
        validateDistanceEvent = null;
        if (IsValidDistance())
        {
            OnHitInvoked();
        }
        else
        {
            validateDistanceEvent = eventQueue.Add(new Timer(validateDistanceCooldown), OnValidateDistance);
        }
    }

    private bool IsValidDistance()
    {
        Vulnerable closest = FindClosestEnemy();
        if(closest == null)
        {
            return false;
        }
        float distance = GetDistance(closest);
        return distance <= MinAttackDistance;
    }

    private Vulnerable FindClosestEnemy()
    {
        return FindClosest(FindEnemy(targetArea.GetVulnerable(MinAttackDistance)));
    }

    private List<Vulnerable> FindEnemy(List<Vulnerable> vulnerableList)
    {
        return vulnerableList
            .Where(v => relationTable.IsEnemy(factionSignature.factionName, v.GetComponent<FactionSignature>().factionName))
            .ToList();
    }

    Vulnerable FindClosest(List<Vulnerable> vulnerableList)
    {
        float minDistance;
        float currentDistance;
        Vulnerable closest = null;
        Vulnerable currentTarget;
        if(vulnerableList != null && vulnerableList.Count > 0)
        {
            if(vulnerableList.Count == 1) { return vulnerableList[0]; }
            closest = vulnerableList[0];
            minDistance = GetDistance(closest);

            for (int index = 1; index < vulnerableList.Count; index++)
            {
                currentTarget = vulnerableList[index];
                currentDistance = GetDistance(currentTarget);
                if (currentDistance < minDistance)
                {
                    minDistance = currentDistance;
                    closest = currentTarget;
                }
            }
        }
        return closest;
    }

    private float GetDistance(Vulnerable target)
    {
        return (target.transform.position - transform.position).magnitude;
    }


}
