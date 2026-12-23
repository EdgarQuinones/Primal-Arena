using System.Collections;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxXAttackRange = 1.5f, maxYAttackRange = 0.5f, 
        attackCooldown = 1.0f, hurtDelay = 0.15f, windupDuration = 0.5f, 
        radius = 0.75f, offset = 0.75f, yHeight = 0.55f;
    [SerializeField]
    private int damage = 10;
    private bool _isAttacking = false;
    public bool isAttacking => _isAttacking;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private GameObject attackVisual;
    [SerializeField] private bool showsAttack = false, unstoppable = false;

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
        animator.SetBool("unstoppable", unstoppable);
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

    public void ShowAttack()
    {
        if (!showsAttack)
            return;

        attackVisual.GetComponent<SpriteRenderer>().enabled = true;

        Vector2 attackPoint = getAttackPoint(offset);
        attackVisual.transform.position = new Vector3(
            attackPoint.x,
            attackPoint.y,
            0);

        float newScale = (radius * 2) / attackVisual.transform.parent.lossyScale.x;
        attackVisual.transform.localScale = new Vector3(newScale, newScale, 1);
    }

    public void HideAttack()
    {
        if (!showsAttack)
            return;

        attackVisual.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void Attack()
    {
        if (enemyHealth.isHurting && enemyMovement.xDistance <= maxXAttackRange && enemyMovement.yDistance <= maxYAttackRange)
            return;

        Collider2D player = GetPlayer(radius, offset);

        if (player != null)
        {
            SoundManager.PlaySound(SoundType.METALSOUND, 1f);
            playerHealth.TakeDamage(damage);
        }
        HideAttack();
    }

    private Collider2D GetPlayer(float radius, float offset)
    {
        return Physics2D.OverlapCircle(
          getAttackPoint(offset),
          radius,
          playerLayer);
    }

    private Vector2 getAttackPoint(float offset)
    {
        return (Vector2)transform.position + (offset * enemyMovement.moveDirection) + new Vector2(0, yHeight);
    }

    private void OnDrawGizmos()
    {
        if (!enemyMovement)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(getAttackPoint(offset), radius);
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
