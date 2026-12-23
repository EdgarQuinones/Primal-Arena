using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using UnityEngine.XR;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Health : MonoBehaviour
{
    [SerializeField]
    private int _maxHealth = 100;
    public int maxHealth => _maxHealth;
    Animator animator;
    [SerializeField]
    private Sprite deathSprite;
    CircleCollider2D cc; 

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
    private bool _isHurting = false;
    public bool isHurting => _isHurting;

    private void Awake()
    {
        _currentHealth = _maxHealth;
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if (gameObject.tag == "Enemy")
            cc = GetComponent<CircleCollider2D>();
    }

    public void HealFlat(int amt)
    {
        if (!isAlive)
            return;

        _currentHealth = Mathf.Min(maxHealth, _currentHealth + amt);
    }

    public void HealPercentage(float amt)
    {
        if (!isAlive)
            return;
    
        _currentHealth = Mathf.RoundToInt(Mathf.Min(maxHealth, _currentHealth + (maxHealth * amt)));
    }

    public void TakeDamage(int dmg)
    {
        if (!isAlive)
            return;

        // Prevent negative numbers
        _currentHealth = Mathf.Max(0, _currentHealth - dmg);

        if (currentHealth <= 0)
        {
            //Debug.Log(gameObject.name + " is defeated!");
            _isAlive = false;
            animator.SetTrigger("Death");
        } else
        {
            //Debug.Log(gameObject.name + " was hit for " + dmg + " damage.\nRemaining Health: " + currentHealth);
            animator.SetTrigger("Hurt");
        }
    }

    public void Death()
    {
        animator.enabled = false;
        sr.sprite = deathSprite;
        if (gameObject.tag == "Enemy")
            cc.enabled = false;
        Invoke("_Death", deathTimer);
    }

    public void SetIsHurting(bool isHurting)
    {
        _isHurting = isHurting;            
    }

    private void _Death()
    {
        Destroy(gameObject);
        if (gameObject.tag == "Player")
            GameManager.GameOver(false);
    }

}



