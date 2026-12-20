using UnityEngine;

public class OnEnemyAttack1 : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Sets enemy's state to attacking so they cannot attack multiple times at once
        animator.GetComponent<EnemyCombat>().SetIsAttacking(true);
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Cooldown begins for next attack
        animator.GetComponent<EnemyCombat>().SetIsAttacking(false);
    }
}
