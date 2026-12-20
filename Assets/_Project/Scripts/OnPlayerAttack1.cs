using UnityEngine;

public class OnPlayerAttack1 : StateMachineBehaviour
{
    private bool isTransitioning;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Sets enemy's state to attacking so they cannot attack multiple times at once
        PlayerCombat.SetIsAttacking(true);
        isTransitioning = false;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (PlayerCombat.inputReceived)
            isTransitioning = true;
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Cooldown begins for next attack if a combo isnt clicked
        if (!isTransitioning)
            PlayerCombat.SetIsAttacking(false);
    }
}
