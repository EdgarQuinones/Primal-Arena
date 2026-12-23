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
    [SerializeField] private LayerMask enemyLayer;
    PlayerFollowMouse playerFollowMouse;
    private Animator animator;
    private Rigidbody2D rb;
    private Health health;

    public static bool canReceiveInput = true;
    public static bool inputReceived = false;
    public static bool isAttacking = false;
    private static PlayerCombat Instance;

    [Header("Attack 1")]
    [SerializeField] private int attack1Damage = 35;
    [SerializeField] private float _attack1Cooldown = 1.0f;
    [SerializeField] private float attack1Height = 0.2f;
    [SerializeField] private float attack1Radius = 0.75f;
    [SerializeField] private float attack1Offset = 1.0f;
   
    private float _attack1Next;
    public float attack1Cooldown => _attack1Cooldown;
    public float attack1Next => _attack1Next;

    [Header("Attack 2")]
    [SerializeField] private int attack2Damage = 35;
    [SerializeField] private float _attack2Cooldown = 1.0f;
    [SerializeField] private float attack2Height = 0.2f;
    [SerializeField] private float attack2Radius = 0.75f;
    [SerializeField] private float attack2Offset = 1.0f;

    private float _attack2Next;
    public float attack2Cooldown => _attack2Cooldown;
    public float attack2Next => _attack2Next;

    private void Awake()
    {
        Instance = this;
        playerFollowMouse = GetComponent<PlayerFollowMouse>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        _attack1Next = 0;
        _attack2Next = 0;
    }

    // Called every time player presses M1
    public void OnAttack1(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return; 

        if (!canReceiveInput || GameManager.isPaused || health.isHurting || isAttacking)
            return;

        animator.SetTrigger("Attack1");
    }

    public void OnAttack2(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!canReceiveInput || GameManager.isPaused || health.isHurting || isAttacking)
            return;

        animator.SetTrigger("Attack2");
    }

    private void Update()
    {
        animator.SetBool("canAttack1", Time.time > attack1Next);
        animator.SetBool("canAttack2", Time.time > attack2Next);
    }

    public void SetIsAttacking(bool attacking)
    {
        if (isAttacking && !attacking)
        {
            canReceiveInput = true;
        }

        isAttacking = attacking;
    }

    // Basic attack
    public void AttackOne()
    {
        if (health.isHurting)
            return;

        //Debug.Log("Attack1");

        // Tracks every single enemy that was in the collider on the frame
        // that the player attacked
        Collider2D[] currentEnemies = GetEnemies(getAttackPoint(attack1Offset, attack1Height), attack1Radius);

        if (currentEnemies.Length != 0)
        {
            SoundManager.PlaySound(SoundType.METALSOUND, 1f);
        }

        foreach (Collider2D enemy in currentEnemies)
        {
            //Debug.Log("Enemy Hit by ability 1!");
            Health enemyHealth = enemy.GetComponent<Health>();

            enemyHealth.TakeDamage(attack1Damage);
        }
    }

    public void SetPlayerAttack1Cooldown()
    {
        _attack1Next = Time.time + attack1Cooldown;
    }

    public void SetPlayerAttack2Cooldown()
    {
        _attack2Next = Time.time + attack2Cooldown;
    }

    // Attack with knockback and larger radius
    public void AttackTwo()
    {
        if (health.isHurting)
            return;

        // Tracks every single enemy that was in the collider on the frame
        // that the player attacked
        Collider2D[] currentEnemies = GetEnemies(getAttackPoint(attack2Offset, attack2Height), attack2Radius);

        if (currentEnemies.Length != 0)
        {
            SoundManager.PlaySound(SoundType.METALSOUND, 0.5f);
        }

        // Knock back every enemy
        foreach (Collider2D enemy in currentEnemies)
        {
            //Debug.Log("Enemy Hit!");
            Health enemyHealth = enemy.GetComponent<Health>();

            enemyHealth.TakeDamage(attack2Damage);
        }
    }

    // Allows different attacks to have different offsets and radius
    private Collider2D[] GetEnemies(Vector2 attackPoint, float radius)
    {
        return Physics2D.OverlapCircleAll(
          attackPoint,
          radius,
          enemyLayer);
    }

    // Gets the location the attack will be, based on the last direction the player faced,
    // and some tweaking variables 
    private Vector2 getAttackPoint(float offset, float height)
    {
        return (Vector2)transform.position + (offset * (new Vector2(playerFollowMouse.lastDirection.x, height)));
    }

    // Test player attack collider
    private void OnDrawGizmos()
    {
        if (playerFollowMouse == null)
            return;

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(
            getAttackPoint(attack1Offset, attack1Height),
            attack1Radius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            getAttackPoint(attack2Offset, attack2Height),
            attack2Radius);
    }
}
