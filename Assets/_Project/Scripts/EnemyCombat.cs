using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxAttackRange = 1.5f, attackCooldown = 1.0f;
    [SerializeField]
    private int damage = 10;
    private bool canHit = true;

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
       if (enemyMovement.currentRange <= maxAttackRange && Time.time > nextAttack && canHit)
        {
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
