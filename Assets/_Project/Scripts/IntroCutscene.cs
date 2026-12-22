using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class IntroCutscene : MonoBehaviour
{
    [SerializeField] private TMP_Text storyText;

    [TextArea(2, 5)]
    [SerializeField] private string[] storyLines;

    [SerializeField] private float typingSpeed = 0.04f;
    [SerializeField] private float lineDelay = 2f;
    private AudioSource typeWriterSound;
    
    private void Start()
    {
        StartCoroutine(PlayIntro());
        typeWriterSound = GetComponent<AudioSource>();
    }

    private IEnumerator PlayIntro()
    {
        foreach (string line in storyLines)
        {
            storyText.text = "";

            foreach (char letter in line)
            {
                storyText.text += letter;
                yield return new WaitForSecondsRealtime(typingSpeed);
            }
            typeWriterSound.Stop();
            yield return new WaitForSecondsRealtime(lineDelay);
        }

        SceneManager.LoadScene("Game");
    }

    public void Skip()
    {
        SceneManager.LoadScene("Game");
    }
}