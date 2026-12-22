using UnityEngine;

public class OnMoving : StateMachineBehaviour
{
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponent<PlayerCombat>().SetIsAttacking(false);
        PlayerCombat.canReceiveInput = true;
    }


    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (PlayerCombat.inputReceived && !PlayerCombat.isAttacking)
        {
            animator.SetTrigger("Attack1");
            PlayerCombat.canReceiveInput = false;
            PlayerCombat.inputReceived = false;
            animator.GetComponent<PlayerCombat>().SetIsAttacking(false);
        }
    }
}