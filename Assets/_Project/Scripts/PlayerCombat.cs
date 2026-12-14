using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField]
    private LayerMask enemyLayer;
    PlayerFollowMouse playerMovement;

    // Ability stats
    [Header("Attack Stats")]
    [SerializeField]
    private float radius = 0.75f, offset = 1.0f;
    [SerializeField]
    private int damage = 35;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerFollowMouse>();
    }

    // Called every time player presses M1
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        Debug.Log("Player Attack!");

        // Tracks every single enemy that was in the collider on the frame
        // that the player attacked
        Collider2D[] currentEnemies = Physics2D.OverlapCircleAll(
          getAttackPoint(),
          radius,
          enemyLayer);
        
        foreach (Collider2D enemy in currentEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();

            enemyHealth.takeDamage(damage);
        }

    }

    // Gets the location the attack will be, based on the last direction the player faced,
    // and some tweaking variables 
    private Vector2 getAttackPoint()
    {
        return (Vector2)transform.position + (offset * playerMovement.lastDirection);
    }

    // Test player attack collider
    private void OnDrawGizmos()
    {
        if (playerMovement == null)
            return;

        Gizmos.color = new Color(0.75f, 0.0f, 0.0f, 0.75f);
        Gizmos.DrawWireSphere(
            getAttackPoint(),
            radius);
    }

}
