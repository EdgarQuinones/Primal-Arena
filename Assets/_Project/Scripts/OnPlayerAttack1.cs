using UnityEngine;

public class OnPlayerAttack1 : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponent<PlayerCombat>().SetIsAttacking(true);
    }
}
