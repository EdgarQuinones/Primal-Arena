using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    private void Start()
    {
        MenuMusic.PlayMusic();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Intro");
    }

    public void Settings()
    {
        SceneManager.LoadScene("Settings");
    }
}
