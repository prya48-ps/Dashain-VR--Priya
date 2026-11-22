using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioSceneTransition : MonoBehaviour
{
    public AudioSource audioSource; // Reference to the AudioSource component

    void Start()
    {
        // Ensure audio is not playing at the start (in case it's already playing)
        audioSource.Stop();

        // Start the coroutine to handle the audio delay and scene transition
        StartCoroutine(PlayAudioAndTransition());
    }

    private IEnumerator PlayAudioAndTransition()
    {
        // Wait for 3 seconds after the scene starts
        yield return new WaitForSeconds(3f);

        // Play the audio after the 3-second delay
        audioSource.Play();

        // Wait for the audio to finish
        yield return new WaitForSeconds(audioSource.clip.length);

        // Once audio is done, load Scene 2
        SceneManager.LoadScene(1); // Assuming scene 2 is at index 1 (0-based index)
    }
}
