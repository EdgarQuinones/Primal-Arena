using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameResultText;
    [SerializeField] private GameObject gameOverPanel;

    public void Setup(bool win)
    {
        gameOverPanel.SetActive(true);
        
        if (win)
        {
            gameResultText.color = Color.green;
            gameResultText.text = "You Win!";
        }
        else
        {
            gameResultText.color = Color.red;
            gameResultText.text = "Game Over";
        }
    }
}
