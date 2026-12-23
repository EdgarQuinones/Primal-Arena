using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(PlayerFollowMouse))]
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
    private float Xspeed = 3.2f, Yspeed = 3.8f;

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
        if (!health.isAlive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (health.isHurting)
        {
            rb.linearVelocity = new Vector2(moveInput.x * Xspeed, moveInput.y * Yspeed) / 2;
            return;
        }

        rb.linearVelocity = new Vector2(moveInput.x * Xspeed, moveInput.y * Yspeed);
    }

    private void Update()
    {
        if (!health.isAlive || GameManager.isPaused)
            return;
   

        // If mouse position is on left side of player,
        // flip sprite, otherwise keep original sprite
        sr.flipX = playerFollowMouse.lastDirection.x < 0;

        // If moving, set running animation to true
        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 0.01);
    }
}
    