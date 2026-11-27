using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class AnimationControllerMove : MonoBehaviour
{
    private NavMeshAgent meshAgent;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        meshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("Speed", meshAgent.velocity.magnitude);
    }

    public void Disable()
    {
        int layerIndex = animator.GetLayerIndex("Move");
        animator.SetLayerWeight(layerIndex, 0);
    }
}
