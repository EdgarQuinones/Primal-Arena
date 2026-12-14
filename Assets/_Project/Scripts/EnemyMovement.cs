using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform player;
    private Vector2 moveDirection;

    [SerializeField]
    private float speed = 2.0f, minRange = 1.0f;

    private float _currentRange;
    public float currentRange => _currentRange;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        // Gets direction of player relative to enemy
        Vector3 direction = (player.position - transform.position).normalized;
        _currentRange = (player.position - transform.position).magnitude;
        moveDirection = direction;
    }

    private void FixedUpdate()
    {
        if (!player)
            return;

        // Moves enemy toward player
        if (_currentRange >= minRange)
            rb.linearVelocity = moveDirection * speed;
        else
            rb.linearVelocity = Vector2.zero;
    }
}
