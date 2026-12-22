using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ButtonSounds : MonoBehaviour
{
    private static ButtonSounds Instance;

    [SerializeField] private AudioClip buttonPress;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    public static void ButtonPress()
    {
        Instance.audioSource.PlayOneShot(Instance.buttonPress);
    }
}