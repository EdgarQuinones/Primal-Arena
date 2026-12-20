using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxXAttackRange = 1.5f, maxYAttackRange = 0.5f, attackCooldown = 1.0f, hurtDelay = 0.15f;
    [SerializeField]
    private int damage = 10;
    private bool _isAttacking = false;
    public bool isAttacking => _isAttacking;

    private float nextAttack;

    Health playerHealth, enemyHealth;
    EnemyMovement enemyMovement;
    Animator animator;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        enemyHealth = GetComponent<Health>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!playerHealth)
            return;

        if (isAttacking)
            return;

        if ((enemyMovement.xDistance <= maxXAttackRange && enemyMovement.yDistance <= maxYAttackRange) && Time.time > nextAttack && !enemyHealth.isHurting)
            animator.SetTrigger("Attack1");
    }

    public void Attack()
    {
        if (enemyHealth.isHurting)
        {
            //Debug.Log("INTTERUPTED");
            return;
        }
        if (enemyMovement.xDistance > maxXAttackRange || enemyMovement.yDistance > maxYAttackRange)
        {
            //Debug.Log("OUT OF RANGE");
            return;
        }

        playerHealth.TakeDamage(damage);
    }

    public void SetIsAttacking(bool isAttacking)
    {
        _isAttacking = isAttacking;

        if (!isAttacking)
            nextAttack = Time.time + attackCooldown;
    }

    public void Hurt()
    {
        if (Time.time <= nextAttack)
        {
            nextAttack += hurtDelay;
        }
    }
}
