using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform player;
    private Vector2 moveDirection;
    private SpriteRenderer sr;
    private Animator animator;
    private EnemyCombat enemyCombat;
    private Health health;

    [SerializeField]
    private float speed = 2.0f, minRange = 1.0f;

    private float _currentRange;
    public float currentRange => _currentRange;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        enemyCombat = GetComponent<EnemyCombat>();
        health = GetComponent<Health>();
    }

    private void Update()
    {
        // Gets direction of player relative to enemy
        if (!player)
            return; 

        Vector3 direction = (player.position - transform.position).normalized;
        _currentRange = (player.position - transform.position).magnitude;
        moveDirection = direction;

        sr.flipX = moveDirection.x < 0;
    }

    private void FixedUpdate()
    {
        if (!player)
            return;

        if (enemyCombat.isAttacking || !health.isAlive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Moves enemy toward player
        if (_currentRange >= minRange)
            rb.linearVelocity = moveDirection * speed;
        else
            rb.linearVelocity = Vector2.zero;

        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 0.01);
    }
}
