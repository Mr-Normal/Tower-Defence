using UnityEngine;

public class LayerWeightStateMachine : StateMachineBehaviour
{
    private Timer timerAnimation;
    public float timeForWeightFade = 1.4f;

    public float debug_timeFade;

    private void Awake()
    {
        timerAnimation = new Timer(1.4f);
    }
    // OnStateEnter is called before OnStateEnter is called on any state inside this state machine
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timerAnimation.Start();
    }

    // OnStateUpdate is called before OnStateUpdate is called on any state inside this state machine
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        debug_timeFade = timerAnimation.GetNormalizedTimeRemaining();
        SetWeightByTime(animator, layerIndex, timerAnimation);
    }

    private static void SetWeightByTime(Animator animator, int layerIndex, Timer timer)
    {
        float weight = timer.GetNormalizedTimeRemaining();
        animator.SetLayerWeight(layerIndex, weight);
    }

    // OnStateExit is called before OnStateExit is called on any state inside this state machine
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //}

    // OnStateMove is called before OnStateMove is called on any state inside this state machine
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateIK is called before OnStateIK is called on any state inside this state machine
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMachineEnter is called when entering a state machine via its Entry Node
    //override public void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
    //{
    //    
    //}

    // OnStateMachineExit is called when exiting a state machine via its Exit Node
    //override public void OnStateMachineExit(Animator animator, int stateMachinePathHash)
    //{
    //    
    //}
}
