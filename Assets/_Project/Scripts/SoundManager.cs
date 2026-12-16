using UnityEngine;

public enum SoundType
{
    ATTACKSWORD1,
    AXE,
    HURTKNIGHT,
    HURTORC,
    DEATHKNIGHT,
    DEATHORC,
    FOOTSTEP
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] 
    private AudioClip[] soundList;
    private static SoundManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType sound, float volume = 1)
    {
        instance.audioSource.PlayOneShot(instance.soundList[(int)sound], volume);
    }
}
