using UnityEngine;

public class Intercom : MonoBehaviour
{
    [Header("Intercom Settings")]
    public int soundLevel = 3;          // Level of sound to broadcast to AI
    private AudioSource audioSource;    // Reference to the AudioSource component

    private void Awake()
    {
        // Try to get the AudioSource component on this GameObject
        audioSource = GetComponent<AudioSource>();

        // Ensure there's an AudioSource component
        if (audioSource == null)
        {
            Debug.LogError("No AudioSource found on Intercom object! Please add one in the Inspector.");
        }
    }

    public void playIntercomSound()
    {
        // Check if the audioSource is set and play sound if it is
        if (audioSource != null)
        {
            // Play the audio clip from AudioSource
            audioSource.Play();

            // Notify the SoundManager to alert AI
            SoundManager.Instance.MakeSound(transform.position, soundLevel);
            Debug.Log("Intercom sound played and AI alerted.");
        }
        else
        {
            Debug.LogWarning("AudioSource is missing. Cannot play intercom sound.");
        }
    }
}
