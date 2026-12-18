using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager Instance; 
    [SerializeField] private GameOverScreen gameOverScreen;
    [SerializeField] private WaveSpawner waveSpawner;

    private bool _gameOver = false;
    public static bool gameOver => Instance._gameOver;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        MenuMusic.StopMusic();
    }

    public void Again()
    {
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public static void GameOver(bool win)
    {
        Instance._gameOver = true;
        if (win)
        {
            //Debug.Log("Game over, Player won!");
            Instance.gameOverScreen.Setup(Instance.waveSpawner.wavesSurvived);
        } else
        {
            //Debug.Log("Game over, Player lost...");
            Instance.gameOverScreen.Setup(Instance.waveSpawner.wavesSurvived);
        }
    }
}
