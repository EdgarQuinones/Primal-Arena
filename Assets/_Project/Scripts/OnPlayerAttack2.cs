using UnityEngine;

public class OnPlayerAttack2 : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponent<PlayerCombat>().SetIsAttacking(true);
    }
}
