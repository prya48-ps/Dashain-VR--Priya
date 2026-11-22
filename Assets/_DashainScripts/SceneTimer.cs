using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTimer : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip voiceOverClip;

    [Header("Scene Settings")]
    public string nextSceneName;

    [Header("Timing Settings")]
    public float delayBeforeVoiceOver = 50f; // default 3 minutes

    private void Start()
    {
        Invoke(nameof(PlayVoiceOver), delayBeforeVoiceOver);
    }

    private void PlayVoiceOver()
    {
        if (audioSource != null && voiceOverClip != null)
        {
            audioSource.PlayOneShot(voiceOverClip);
            Invoke(nameof(LoadNextScene), voiceOverClip.length);
        }
        else
        {
            Debug.LogWarning("Missing AudioSource or VoiceOverClip.");
            LoadNextScene();
        }
    }

    private void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("Next scene name not set in SceneTimer!");
        }
    }
}
