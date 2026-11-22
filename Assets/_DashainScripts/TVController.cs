using UnityEngine;
using UnityEngine.Video;

public class TVController : MonoBehaviour
{
    [Header("TV Components")]
    public VideoPlayer videoPlayer;
    public AudioSource audioSource;

    [Header("TV Visuals")]
    public GameObject blackOverlay; // Assign a black plane or RawImage over the screen

    [Header("Video Clips")]
    public VideoClip[] videoClips;

    private int currentVideoIndex = 0;
    private bool isTVOn = false; // START OFF
    private bool isMuted = false;

    void Start()
    {
        if (videoClips.Length == 0)
        {
            Debug.LogError("No video clips assigned.");
            return;
        }

        // Setup audio from video
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.EnableAudioTrack(0, true);
        videoPlayer.SetTargetAudioSource(0, audioSource);

        SetTVVisual(false); // Show black overlay = TV OFF
        videoPlayer.clip = videoClips[currentVideoIndex]; // Prepare the video but don't play it
    }

    private void PlayClip(int index)
    {
        videoPlayer.clip = videoClips[index];
        videoPlayer.Play();
    }

    public void ToggleTV()
    {
        isTVOn = !isTVOn;

        if (isTVOn)
        {
            videoPlayer.Play();
            audioSource.mute = isMuted;
        }
        else
        {
            videoPlayer.Pause();
            audioSource.mute = true;
        }

        SetTVVisual(isTVOn);
    }

    public void StopVideo()
    {
        videoPlayer.Stop();
        audioSource.mute = true;
        SetTVVisual(false); // Show black overlay (TV off look)
        isTVOn = false;
    }

    private void SetTVVisual(bool on)
    {
        if (blackOverlay != null)
        {
            blackOverlay.SetActive(!on);
        }
    }

    public void NextChannel()
    {
        currentVideoIndex = (currentVideoIndex + 1) % videoClips.Length;
        PlayClip(currentVideoIndex);
    }

    public void RestartVideo()
    {
        videoPlayer.time = 0;
        videoPlayer.Play();
    }

    public void VolumeUp()
    {
        audioSource.volume = Mathf.Clamp(audioSource.volume + 0.1f, 0f, 1f);
    }

    public void VolumeDown()
    {
        audioSource.volume = Mathf.Clamp(audioSource.volume - 0.1f, 0f, 1f);
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        audioSource.mute = isMuted;
    }
}
