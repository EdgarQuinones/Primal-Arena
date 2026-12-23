using UnityEngine;

public class OnPlayerTransition1 : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerCombat.canReceiveInput = true;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (PlayerCombat.inputReceived)
        {
            PlayerCombat.canReceiveInput = false;
            PlayerCombat.inputReceived = false;
            animator.SetTrigger("Attack2");
        }
    }


}
