using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField]
    private float maxAttackRange = 1.5f, attackCooldown = 1.0f;
    [SerializeField]
    private int damage = 10;

    private float nextAttack;

    Health playerHealth;
    EnemyMovement enemyMovement;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
    }

    private void Update()
    {
       if (enemyMovement.currentRange <= maxAttackRange && Time.time > nextAttack)
        {
            Debug.Log("Enemy Attack!");
            playerHealth.takeDamage(damage);
            nextAttack = Time.time + attackCooldown;
        }
    }

    private void Attack()
    {

    }
}
