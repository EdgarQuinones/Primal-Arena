using UnityEngine;

public class OnBossMoving : StateMachineBehaviour
{
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private float phaseTwoSpeed = 4f;
    [SerializeField] private float phaseThreeSpeed = 5f;
    [SerializeField] private float attackRange = 1.5f;
    bool attackSelected = false;

    Health health;
    Transform player;
    Rigidbody2D rb;
    SpriteRenderer sr;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = animator.GetComponent<Rigidbody2D>();
        health = animator.GetComponent<Health>();
        sr = animator.GetComponent<SpriteRenderer>();
        attackSelected = false;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Attacl se;ected: " + attackSelected);
        Debug.Log(" hurting: "+health.isHurting);

        if (attackSelected || health.isHurting)
            return;

        if (health.currentHealth < health.maxHealth / 4f)
        {
            speed = phaseThreeSpeed;
        }
        if (health.currentHealth <= health.maxHealth / 2f)
        {
            speed = phaseTwoSpeed;
        }
        
        Vector2 newPos = Vector2.MoveTowards(rb.position, player.position, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
        sr.flipX = player.position.x - rb.position.x < 0;
        bool withinRange = Vector2.Distance(player.position, rb.position) <= attackRange;

        Debug.Log("Boss speed: " + speed);
        Debug.Log("moving to new position: " + newPos);

        if (!withinRange)
            return;

        int randNum = Random.Range(0, 100);

        if (health.currentHealth > health.maxHealth / 2f)
        {
            // only attack 1
            animator.SetTrigger("Attack1");
        }
        else if (health.currentHealth > health.maxHealth / 4f)
        {
            // attack 1 and 2
            if (randNum < 60)
                animator.SetTrigger("Attack1");
            else
                animator.SetTrigger("Attack2");
        }
        else
        {
            // attack 1, 2, and 3
            // attack 1 and 2
            if (randNum < 40)
                animator.SetTrigger("Attack1");
            else if (randNum < 75)
                animator.SetTrigger("Attack2");
            else
                animator.SetTrigger("Attack3");
        }
        attackSelected = true;
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");
        animator.ResetTrigger("Attack3");
    }

}
