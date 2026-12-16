using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int MaxHealth = 100;
    Animator animator;

    [SerializeField]
    private float deathTimer = 1.0f;

    private int _currentHealth;
    SpriteRenderer sr;
    Rigidbody2D rb;
    Color originalColor;
    Color hurtColor = Color.white;
    public int currentHealth => _currentHealth;
    private bool _isAlive = true;
    public bool isAlive => _isAlive;

    private void Awake()
    {
        _currentHealth = MaxHealth;
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int dmg)
    {
        if (!isAlive)
            return;

        // Prevent negative numbers
        _currentHealth = Mathf.Max(0, _currentHealth - dmg);

        Debug.Log(gameObject.name +" was hit for " + dmg + " damage.\nRemaining Health: " + currentHealth);

        animator.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            _isAlive = false;
            animator.SetTrigger("Death");
            animator.SetBool("isAlive", isAlive);
        }
    }

    public void Death()
    {
        Invoke("_Death", deathTimer);
    }

    private void _Death()
    {
        gameObject.SetActive(false);
    }

}



