using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager Instance; 
    [SerializeField] private GameOverScreen gameOverScreen;
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private GameObject pauseMenu;

    private bool _gameOver = false;
    public static bool gameOver => Instance._gameOver;
    private bool _isPaused = false;
    public static bool isPaused => Instance._isPaused;

    private bool _lastWave = false;
    public static bool lastWave => Instance._lastWave;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        MenuMusic.StopMusic();
        Time.timeScale = 1;
    }

    public void Again()
    {
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        _isPaused = !isPaused;
        pauseMenu.SetActive(_isPaused);
        Time.timeScale = _isPaused ? 0f : 1f;
    }

    public static void LastWave()
    {
        Instance._lastWave = true;
    }

    public static void GameOver(bool win)
    {
        Instance._gameOver = true;
        Time.timeScale = 0;
        if (win)
        {
            //Debug.Log("Game over, Player won!");
            Instance.gameOverScreen.Setup(true);
        } else
        {
            //Debug.Log("Game over, Player lost...");
            Instance.gameOverScreen.Setup(false);
        }
    }
}
