using UnityEngine;

public enum SoundType
{
    ATTACKSWORD1,
    AXE,
    HURTKNIGHT,
    HURTORC,
    DEATHKNIGHT,
    DEATHORC,
    FOOTSTEP,
    WARHORN,
    FIRESLASH,
    METALSOUND
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;
    private static SoundManager Instance; 
    private AudioSource audioSource;
    [SerializeField] private AudioSource crowdNoise;
    [SerializeField] private AudioSource orcRoar;
    [SerializeField] private AudioSource fightingMusic;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType sound, float volume = 1)
    {
        Instance.audioSource.PlayOneShot(Instance.soundList[(int)sound], volume);   
    }
}
