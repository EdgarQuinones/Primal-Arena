using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private SpriteRenderer sr;
    private PlayerFollowMouse playerFollowMouse;
    private Animator animator;
    private PlayerCombat playerCombat;
    private Health health;

    [SerializeField]
    private float speed = 5.0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerFollowMouse = GetComponent<PlayerFollowMouse>();
        animator = GetComponent<Animator>();
        playerCombat = GetComponent<PlayerCombat>();
        health = GetComponent<Health>();
    }

    // New input system uses unity events 
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    
    private void FixedUpdate()
    {
        if (!health.isAlive || playerCombat.isAttacking)
            return;

        rb.linearVelocity = moveInput * speed;
    }

    private void Update()
    {
        if (!health.isAlive)
            return;

        if (playerCombat.isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // If mouse position is on left side of player,
        // flip sprite, otherwise keep original sprite
        sr.flipX = playerFollowMouse.lastDirection.x < 0;

        // If moving, set running animation to true
        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 0.01);
    }
}
