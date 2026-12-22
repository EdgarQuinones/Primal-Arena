using System.Collections;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxXAttackRange = 1.5f, maxYAttackRange = 0.5f, 
        attackCooldown = 1.0f, hurtDelay = 0.15f, windupDuration = 0.5f, radus = 0.75f, offset = 075f;
    [SerializeField]
    private int damage = 10;
    private bool _isAttacking = false;
    public bool isAttacking => _isAttacking;
    [SerializeField] private LayerMask playerLayer;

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

        if (isAttacking || enemyHealth.isHurting)
            return;

        if (enemyMovement.xDistance <= maxXAttackRange && enemyMovement.yDistance <= maxYAttackRange && Time.time > nextAttack && !enemyHealth.isHurting)
            animator.SetTrigger("Attack1");
    }

    public void StartWindup()
    {
        StartCoroutine(Windup());
    }

    // Edit windup speed of different enemies
    private IEnumerator Windup()
    {
        animator.speed = 0f;

        yield return new WaitForSeconds(windupDuration);

        animator.speed = 1f;
    }

    public void Attack()
    {
        if (enemyHealth.isHurting && enemyMovement.xDistance <= maxXAttackRange && enemyMovement.yDistance <= maxYAttackRange)
            return;

        SoundManager.PlaySound(SoundType.METALSOUND, 1f);
        playerHealth.TakeDamage(damage);
    }

    private Collider2D[] GetPlayer(float radius, float offset)
    {
        return Physics2D.OverlapCircleAll(
          getAttackPoint(offset),
          radius,
          playerLayer);
    }

    private Vector2 getAttackPoint(float offset)
    {
        //return (Vector2)transform.position + (offset * )); pending
        return new Vector2(0, 0);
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
