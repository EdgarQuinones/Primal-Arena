using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxAttackRange = 1.5f, attackCooldown = 1.0f, attackDuration = 0.25f, hitAfterHurtDelay = 0.25f;
    private float attackFinished;
    [SerializeField]
    private int damage = 10;
    private bool canHit = true, _isAttacking = false, tempCanHit = true, readyToHit;
    public bool isAttacking => _isAttacking;

    private float nextAttack;

    Health playerHealth;
    EnemyMovement enemyMovement;
    Animator animator;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!playerHealth)
            return;

        _isAttacking = Time.time < attackFinished;

        readyToHit = (enemyMovement.currentRange <= maxAttackRange
            && Time.time > nextAttack
            && canHit
            && !isAttacking
            && playerHealth.isAlive);
    }

    private void FixedUpdate()
    {
        if (readyToHit)
        {
            attackFinished = Time.time + attackDuration;
            playerHealth.TakeDamage(damage);
            nextAttack = Time.time + attackCooldown;
            animator.SetTrigger("Attack1");
            readyToHit = false;
        }
    }

    public void CanHit(bool canHit)
    {
        if (canHit)
        {
            tempCanHit = canHit;

            // Gives the enemy a slight stun after being hit to give 
            // the player a benifit for hitting the enemy
            Invoke("_CanHit", hitAfterHurtDelay);
            return;
        }

        this.canHit = canHit;
    }

    private void _CanHit()
    {
        canHit = tempCanHit;
    }
}
