using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class EnterState : StateMachineBehaviour
{

    public bool reviseMove = true;
    public bool reviseRotation = true;
    public float enterMoveThreshold = 0f;
    public float enterRotationThreshold = 0f;

    public bool ignoreMoveInput = false;
    public bool ignoreGravity = false;

    public bool waitTransition = false;

    public string[] enterResetTriggers;
    public string[] enterEvents;
    private bool lastIsTransition = false;

    //OnStateEnter is called before OnStateEnter is called on any state inside this state machine
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

        if (!waitTransition || !animator.IsInTransition(layerIndex))
        {
            ReviseState();
        }


        for (int i = 0; i < enterResetTriggers.Length; i++)
        {
            animator.ResetTrigger(enterResetTriggers[i]);
        }

    }


    private void ReviseState()
    {
        if (reviseMove)
            EventMgr.Instance.Emit<float>(ActorAction.ResetMoveThreshold, enterMoveThreshold);
        if (reviseRotation)
            EventMgr.Instance.Emit<float>(ActorAction.ResetRotationThreshold, enterRotationThreshold);
        EventMgr.Instance.Emit<bool>(ActorAction.IgnoreMoveInput, ignoreMoveInput);
        EventMgr.Instance.Emit<bool>(ActorAction.IgnoreGravity, ignoreGravity);
        for (int i = 0; i < enterEvents.Length; i++)
        {
            EventMgr.Instance.Emit(enterEvents[i]);
        }
    }
    // OnStateUpdate is called before OnStateUpdate is called on any state inside this state machine
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        bool isTransition = animator.IsInTransition(layerIndex);
        if (lastIsTransition && !isTransition && waitTransition)
        {
            ReviseState();
        }
        lastIsTransition = isTransition;
    }

    // OnStateExit is called before OnStateExit is called on any state inside this state machine
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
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
