using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxAttackRange = 1.5f, attackCooldown = 1.0f, attackDuration = 0.25f;
    private float attackFinished;
    [SerializeField]
    private int damage = 10;
    private bool canHit = true, _isAttacking = false;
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
        _isAttacking = Time.time < attackFinished;

        if (enemyMovement.currentRange <= maxAttackRange && Time.time > nextAttack && canHit && !isAttacking && playerHealth.isAlive)
        {
            attackFinished = Time.time + attackDuration;
            playerHealth.TakeDamage(damage);
            nextAttack = Time.time + attackCooldown;
            animator.SetTrigger("Attack1");
        }
    }
    public void CanHit(bool canHit)
    {
        this.canHit = canHit;
    }
}
