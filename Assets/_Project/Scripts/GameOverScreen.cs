using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text wavesText;

    public void Setup(int score)
    {
        gameObject.SetActive(true);
        wavesText.text = score.ToString() + " waves survived";
    }
}
