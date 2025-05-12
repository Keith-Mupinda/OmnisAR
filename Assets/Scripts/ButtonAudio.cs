using UnityEngine;

public class ButtonAudioPlayer : MonoBehaviour
{
    public AudioSource audioSource;

    public void ToggleAudio()
    {
        if (audioSource == null) return;

        if (audioSource.isPlaying)
        {
            audioSource.Pause();  // Pause if already playing
        }
        else
        {
            audioSource.Play();   // Play if paused or stopped
        }
    }
}
