using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    public int soundLevel = 3; // Set the sound level for AI
    private AudioSource audioSource; // Reference to the AudioSource

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void EmitSound()
    {
        // Call SoundManager to alert AI and other systems
        SoundManager.Instance.MakeSound(transform.position, soundLevel);

        // Play the sound file
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
