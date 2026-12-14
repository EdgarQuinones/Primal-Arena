using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int MaxHealth = 100;

    [SerializeField]
    private float flashDuration = 0.25f;

    private int _currentHealth;
    SpriteRenderer sr;
    Color originalColor;
    Color hurtColor = Color.white;
    public int currentHealth => _currentHealth;

    private void Awake()
    {
        _currentHealth = MaxHealth;
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    public void takeDamage(int dmg)
    {
        // Prevent negative numbers if in the future they were to gain health
        _currentHealth = Mathf.Max(0, _currentHealth - dmg);

        Debug.Log(this.name + " hurt!\nRemaining Health: "+ currentHealth);

        StartCoroutine(hurtAnimation());

        if (_currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // Using a coroutine, briefly change their color to show
    // they are hurt, then change back to their original color
    private IEnumerator hurtAnimation()
    {
        sr.color = hurtColor;
        yield return new WaitForSeconds(flashDuration);
        sr.color = originalColor;
    }

}

