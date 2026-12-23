using UnityEngine;

public class OnBossMoving : StateMachineBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private float phaseTwoSpeed = 4f;
    [SerializeField] private float phaseThreeSpeed = 5f;

    [Header("Attack Ranges")]
    [SerializeField] private float attack1Range = 1.5f;
    [SerializeField] private float attack2Range = 2f;
    [SerializeField] private float attack3Range = 3f;

    private Health health;
    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    override public void OnStateEnter(
        Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = animator.GetComponent<Rigidbody2D>();
        health = animator.GetComponent<Health>();
        sr = animator.GetComponent<SpriteRenderer>();
    }

    override public void OnStateUpdate(
        Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.IsInTransition(layerIndex) || health.isHurting)
            return;

        // Determine boss phase
        bool phase2 = health.currentHealth <= health.maxHealth / 2f;
        bool phase3 = health.currentHealth <= health.maxHealth / 4f;

        // Determine movement speed
        float currentSpeed = speed;

        if (phase3)
            currentSpeed = phaseThreeSpeed;
        else if (phase2)
            currentSpeed = phaseTwoSpeed;

        // Move towards player
        Vector2 newPos = Vector2.MoveTowards(
            rb.position,
            player.position,
            currentSpeed * Time.fixedDeltaTime);

        rb.MovePosition(newPos);

        sr.flipX = player.position.x - rb.position.x < 0;

        // Check distance
        float distance = Vector2.Distance(player.position, rb.position);
        bool withinAbility1Range = distance <= attack1Range;
        bool withinAbility2Range = distance <= attack2Range;
        bool withinAbility3Range = distance <= attack3Range;

        // Check cooldowns
        bool canAttack1 = animator.GetBool("canAttack1");
        bool canAttack2 = animator.GetBool("canAttack2");
        bool canAttack3 = animator.GetBool("canAttack3");

        // Assign weights to available abilities
        // based on phase of the boss
        int weight1 = 0;
        int weight2 = 0;
        int weight3 = 0;

        if (withinAbility1Range && canAttack1)
            weight1 = phase3 ? 40 : phase2 ? 60 : 100;

        if (phase2 && withinAbility2Range && canAttack2)
            weight2 = phase3 ? 35 : 40;

        if (phase3 && withinAbility3Range && canAttack3)
            weight3 = 25;

        int totalWeight = weight1 + weight2 + weight3;

        // Any attacks that trigger but aren't run due to cooldowns
        // or other issues are reset.
        ResetAttackTriggers(animator);

        // No available abilities, continue moving
        if (totalWeight == 0)
            return;

        // Randomly select an available ability
        int roll = Random.Range(0, totalWeight);

        if (roll < weight1)
        {
            animator.SetTrigger("Attack1");
        }
        else if (roll < weight1 + weight2)
        {
            animator.SetTrigger("Attack2");
        }
        else
        {
            animator.SetTrigger("Attack3");
        }
    }

    override public void OnStateExit(
        Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        ResetAttackTriggers(animator);
    }

    private void ResetAttackTriggers(Animator animator)
    {
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");
        animator.ResetTrigger("Attack3");
    }
}