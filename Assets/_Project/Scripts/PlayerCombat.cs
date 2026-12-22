using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(PlayerFollowMouse))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Health))]
public class PlayerCombat : MonoBehaviour
{
    [SerializeField]
    private LayerMask enemyLayer;
    PlayerFollowMouse playerFollowMouse;
    private Animator animator;
    private Rigidbody2D rb;
    private Health health;

    public static bool canReceiveInput = true;
    public static bool inputReceived = false;

    private static PlayerCombat Instance;

    // Ability stats
    [Header("Attack Stats")]
    [SerializeField]
    private int damage = 35;
    [SerializeField]
    private float attackCooldown = 1.0f, attackHeight = 0.2f, 
        radiusAttack1 = 0.75f, radiusAttack2 = 1,
        offsetAttack1 = 1.0f, offsetAttack2 = 1.25f;
    public static bool isAttacking = false;
    private float nextAttack;



    private void Awake()
    {
        Instance = this;
        playerFollowMouse = GetComponent<PlayerFollowMouse>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        nextAttack = Time.time + attackCooldown;
    }

    // Called every time player presses M1
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return; 

        if (!canReceiveInput || Time.time < nextAttack || GameManager.isPaused || health.isHurting)
            return;

        inputReceived = true;
        canReceiveInput = false;
    }

    public void SetIsAttacking(bool attacking)
    {
        if (isAttacking && !attacking)
        {
            nextAttack = Time.time + attackCooldown;
            canReceiveInput = true;
        }

        isAttacking = attacking;
    }

    // Basic attack
    public void AttackOne()
    {
        if (health.isHurting)
            return;

        // Tracks every single enemy that was in the collider on the frame
        // that the player attacked
        Collider2D[] currentEnemies = GetEnemies(radiusAttack1, offsetAttack1);

        if (currentEnemies.Length != 0)
            SoundManager.PlaySound(SoundType.METALSOUND, 1f);

        foreach (Collider2D enemy in currentEnemies)
        {
            //Debug.Log("Enemy Hit!");
            Health enemyHealth = enemy.GetComponent<Health>();

            enemyHealth.TakeDamage(damage);
        }
    }

    // Attack with knockback and larger radius
    public void AttackTwo()
    {
        if (health.isHurting)
            return;

        // Tracks every single enemy that was in the collider on the frame
        // that the player attacked
        Collider2D[]  currentEnemies = GetEnemies(radiusAttack2, offsetAttack2);

        if (currentEnemies.Length != 0)
            SoundManager.PlaySound(SoundType.METALSOUND, 1f);

        // Knock back every enemy
        foreach (Collider2D enemy in currentEnemies)
        {
            //Debug.Log("Enemy Hit!");
            Health enemyHealth = enemy.GetComponent<Health>();
            EnemyMovement enemyMovement = enemy.GetComponent<EnemyMovement>();

            enemyHealth.TakeDamage(damage);
        }
    }

    // Allows different attacks to have different offsets and radius
    private Collider2D[] GetEnemies(float radius, float offset)
    {
        return Physics2D.OverlapCircleAll(
          getAttackPoint(offset),
          radius,
          enemyLayer);
    }

    // Gets the location the attack will be, based on the last direction the player faced,
    // and some tweaking variables 
    private Vector2 getAttackPoint(float offset)
    {
        return (Vector2)transform.position + (offset * (new Vector2(playerFollowMouse.lastDirection.x, attackHeight)));
    }

    // Test player attack collider
    //private void OnDrawGizmos()
    //{
    //    if (playerFollowMouse == null)
    //        return;

    //    Gizmos.color = new Color(0.75f, 0.0f, 0.0f, 0.75f);
    //    Gizmos.DrawWireSphere(
    //        getAttackPoint(),
    //        radius);
    //}
}
