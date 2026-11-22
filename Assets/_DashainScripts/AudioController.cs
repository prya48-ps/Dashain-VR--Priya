using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    public AudioMixer mixer;

    public void LowerBackgroundForDialogue()
    {
        mixer.SetFloat("MusicVolume", -20f);    // Lower music
        mixer.SetFloat("AmbientVolume", -15f);  // Lower ambient
    }

    public void RestoreBackground()
    {
        mixer.SetFloat("MusicVolume", 0f);      // Back to full volume
        mixer.SetFloat("AmbientVolume", 0f);
    }
}
