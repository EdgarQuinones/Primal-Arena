using UnityEngine;

public class OnMoving : StateMachineBehaviour
{

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("canreceiveinputReceived: " + PlayerCombat.canReceiveInput);
        Debug.Log("inputReceived: " + PlayerCombat.inputReceived);
        Debug.Log("PlayerCombat.isAttacking: " + PlayerCombat.isAttacking);

        if (PlayerCombat.inputReceived && !PlayerCombat.isAttacking)
        {
            Debug.Log("OnMoving has been triggerred, attack 1 will begin");
            animator.SetTrigger("Attack1");
            PlayerCombat.canReceiveInput = false;
            PlayerCombat.inputReceived = false;
        }
    }
}