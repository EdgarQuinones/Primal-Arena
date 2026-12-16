using UnityEngine;

public class OnHurt : StateMachineBehaviour
{ 
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Debug.Log("Hurt: Enter");

        // While in hit animation, player cannot hit
        if (animator.gameObject.tag == "Player")
        {
            animator.GetComponent<PlayerCombat>().CanHit(false);
        } else
        {
            animator.GetComponent<EnemyCombat>().CanHit(false);
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Debug.Log("Hurt: Exit");

        if (animator.gameObject.tag == "Player")
        {
            animator.GetComponent<PlayerCombat>().CanHit(true);
        } else
        {
            animator.GetComponent<EnemyCombat>().CanHit(true);

        }


    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
