using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioSceneChanger : MonoBehaviour
{
    public AudioSource audioSource;
    public string nextSceneName = "Scene2";

    private bool hasStartedSceneChange = false;

    void Start()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is missing. Loading next scene immediately.");
            LoadNextScene();
        }
    }

    void Update()
    {
        if (!hasStartedSceneChange && audioSource != null && !audioSource.isPlaying)
        {
            hasStartedSceneChange = true; // prevent multiple calls
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("Next scene name is not set in AudioSceneChanger!");
        }
    }
}
