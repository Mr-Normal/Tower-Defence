using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AttackAbility))]
[RequireComponent(typeof(Animator))]
public class AnimationControllerAttack : MonoBehaviour
{
    private Animator animator;
    private AttackAbility attackAbility;

    internal void PlayAttack(float speed)
    {
        animator.SetTrigger("Attack");
        animator.SetFloat("AttackSpeed", speed);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();
        attackAbility = GetComponent<AttackAbility>();
    }

    public void Attack()
    {
        PlayAttack(attackAbility.AttackPerSecond);
    }
}
