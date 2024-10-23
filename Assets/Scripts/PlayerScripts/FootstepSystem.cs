using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepSystem : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip stairwell;
    public AudioClip concrete;
    public AudioClip rug;
    public AudioClip wood;

    public Transform rayStart; // Where the ray starts (usually the player's feet)
    public float range = 0.1f; // Small range for ground detection
    public LayerMask layerMask;

    private RaycastHit hit;

    // Cooldown duration between footstep sounds
    public float footstepCooldown = 0.5f; // Half a second cooldown (adjust as needed)
    private float lastFootstepTime;

    void Update()
    {
        // Draw a debug ray to visualize ground check in the editor
        Debug.DrawRay(rayStart.position, Vector3.down * range, Color.green);
    }

    public void Footstep()
    {
        // Check if enough time has passed since the last footstep sound
        if (Time.time >= lastFootstepTime + footstepCooldown)
        {
            // Raycast downwards from the rayStart to check for ground collision
            if (Physics.Raycast(rayStart.position, Vector3.down, out hit, range, layerMask))
            {
                // Play different footstep sounds based on the surface tag
                if (hit.collider.CompareTag("concrete"))
                {
                    PlayFootstepSound(concrete);
                }
                else if (hit.collider.CompareTag("wood"))
                {
                    PlayFootstepSound(wood);
                }
                else if (hit.collider.CompareTag("rug"))
                {
                    PlayFootstepSound(rug);
                }
                else if (hit.collider.CompareTag("stairwell"))
                {
                    // Echo effect for stairwell or play special clip
                    PlayFootstepSound(stairwell, echo: true);
                }
            }

            // Update the last footstep time to the current time
            lastFootstepTime = Time.time;
        }
    }

    void PlayFootstepSound(AudioClip audioClip, bool echo = false)
    {
        // Slightly randomize pitch for variety
        audioSource.pitch = Random.Range(0.8f, 1.2f);

        // Optional echo effect handling
        if (echo)
        {
            audioSource.reverbZoneMix = 1.0f; // Fully applies reverb effects (set up in Unity Editor)
        }
        else
        {
            audioSource.reverbZoneMix = 0.0f; // Disables reverb effect for normal sounds
        }

        // Play the clip with a slight variation in volume
        audioSource.PlayOneShot(audioClip, Random.Range(0.9f, 1.1f));
    }
}
