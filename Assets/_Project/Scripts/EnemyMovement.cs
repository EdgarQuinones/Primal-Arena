using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Health))]
public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform player;
    private Vector2 _moveDirection = Vector2.down;
    public Vector2 moveDirection => _moveDirection;
    private SpriteRenderer sr;
    private Animator animator;
    private EnemyCombat enemyCombat;
    private Health health;

    [SerializeField]
    private float Xspeed = 2.0f, Yspeed = 2.5f, minXRange = 1.4f, minYRange = 0.5f;

    private float _yDistance;
    public float yDistance => _yDistance;
    private float _xDistance;
    public float xDistance => _xDistance;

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
        if (!player || !health.isAlive)
            return;

        Vector3 direction = (player.position - transform.position).normalized;
        _xDistance = Mathf.Abs((player.position - transform.position).x);
        _yDistance = Mathf.Abs((player.position - transform.position).y);

        if (!enemyCombat.isAttacking)
        {
            _moveDirection = direction;
            sr.flipX = moveDirection.x < 0;
        }

        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 0.01);
    }

    private void FixedUpdate()
    {
        if (!player || !health.isAlive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Moves enemy toward player
        if (!enemyCombat.isAttacking && (xDistance > minXRange || yDistance > minYRange))
        {
            rb.linearVelocity = new Vector2(moveDirection.x * Xspeed, moveDirection.y * Yspeed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

    }
}
