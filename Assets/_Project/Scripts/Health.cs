using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int MaxHealth = 100;
    Animator animator;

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
        // Prevent negative numbers
        _currentHealth = Mathf.Max(0, _currentHealth - dmg);

        animator.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            animator.SetTrigger("Death");    
        }
    }

    public void Death()
    {
        _isAlive = false;
        gameObject.SetActive(false);
        //rb.simulated = false;
        //sr.enabled = false;
        //animator.enabled = false;
    }

}



