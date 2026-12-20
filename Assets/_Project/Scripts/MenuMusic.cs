using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    private AudioSource _audioSource;
    private static MenuMusic Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(transform.gameObject);
        _audioSource = GetComponent<AudioSource>();
    }

    public static void PlayMusic()
    {
        if (Instance._audioSource.isPlaying)
            return;

        Instance._audioSource.Play();
    }

    public static void StopMusic()
    {
        Instance._audioSource.Stop();   
    }
}
