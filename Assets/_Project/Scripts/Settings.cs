using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider, musicSlider, SFXSlider;

    private void Start()
    {
        LoadVolume();
    }

    public void MainMenu()
    {
        DontDestroyOnLoad(transform.gameObject);
        SceneManager.LoadScene("MainMenu");
    }

    public void UpdateMasterVolume(float volume)
    {
        audioMixer.SetFloat("Master", volume);
    }

    public void UpdateMusicVolume(float volume)
    {
        audioMixer.SetFloat("Music", volume);
    }

    public void UpdateSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFX", volume);
    }

    public void SaveVolume()
    {
        audioMixer.GetFloat("Master", out float masterVolume);
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);

        audioMixer.GetFloat("Music", out float musicVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);

        audioMixer.GetFloat("SFX", out float SFXVolume);
        PlayerPrefs.SetFloat("SFXVolume", SFXVolume);
    }

    public void LoadVolume()
    {
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume");
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
        SFXSlider.value = PlayerPrefs.GetFloat("SFXVolume");
    }
}
