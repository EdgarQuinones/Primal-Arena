using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField]
    private LayerMask enemyLayer;
    PlayerFollowMouse playerFollowMouse;
    private Animator animator;
    private Rigidbody2D rb;
    private Health health;

    [SerializeField]
    private float attackDuration = 0.35f, attackCooldown = 1.0f, attackHeight = 0.2f;
    private float nextAttack, attackFinished;
    private bool _isAttacking = false;
    public bool isAttacking => _isAttacking;
    private bool canHit = true;

    // Ability stats
    [Header("Attack Stats")]
    [SerializeField]
    private float radius = 0.75f, offset = 1.0f;
    [SerializeField]
    private int damage = 35;

    private void Awake()
    {
        playerFollowMouse = GetComponent<PlayerFollowMouse>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
    }

    private void Update()
    {
        // Used to prevent movement while player is attacking
        _isAttacking = Time.time < attackFinished;
    }

    // Called every time player presses M1
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || Time.time < nextAttack || !canHit || !health.isAlive)
            return;

        attackFinished = Time.time + attackDuration;

        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("Attack1");

        // Tracks every single enemy that was in the collider on the frame
        // that the player attacked
        Collider2D[] currentEnemies = Physics2D.OverlapCircleAll(
          getAttackPoint(),
          radius,
          enemyLayer);
        
        foreach (Collider2D enemy in currentEnemies)
        {
            Debug.Log("Enemy Hit!");
            Health enemyHealth = enemy.GetComponent<Health>();

            enemyHealth.TakeDamage(damage);
        }

        nextAttack = Time.time + attackCooldown;
    }

    // Gets the location the attack will be, based on the last direction the player faced,
    // and some tweaking variables 
    private Vector2 getAttackPoint()
    {
        return (Vector2)transform.position + (offset * (new Vector2(playerFollowMouse.lastDirection.x, attackHeight)));
    }

    public void CanHit(bool canHit)
    {
        this.canHit = canHit;
    }
}
