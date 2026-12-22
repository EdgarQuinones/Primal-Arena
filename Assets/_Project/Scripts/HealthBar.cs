using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image playerHealthBar;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image bossHealthBar;
    [SerializeField] private GameObject bossUI;
    private Health bossHealth;

    private void Update()
    {
        // On final wave find the singlar enemy with the Enemy tag (boss), 
        // and use that health script to set the health bar
        if (!bossUI.activeSelf && GameManager.lastWave && !GameManager.gameOver)
        {
            bossUI.SetActive(true);
            bossHealth = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Health>();
        }

        playerHealthBar.fillAmount = (float)playerHealth.currentHealth / (float)playerHealth.maxHealth;
        
        if (bossHealth != null)
            bossHealthBar.fillAmount = (float)bossHealth.currentHealth / (float)bossHealth.maxHealth;

        if (GameManager.gameOver)
            bossUI.SetActive(false);
    }
}
