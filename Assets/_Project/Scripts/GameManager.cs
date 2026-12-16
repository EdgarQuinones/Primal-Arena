using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void Again()
    {
        SceneManager.LoadScene("Game");
    }
}
