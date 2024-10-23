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
    public float footstepCooldown = 0.5f; // Half a second cooldown
    private float lastFootstepTime;

    // Variables to check player movement
    private Vector3 lastPosition;
    public float movementThreshold = 0.1f; // Minimum distance player must move before triggering a footstep

    private bool isMoving = false; // Track if the player is currently moving

    void Start()
    {
        lastPosition = transform.position; // Initialize with the player's starting position
    }

    void Update()
    {
        // Draw a debug ray to visualize ground check in the editor
        Debug.DrawRay(rayStart.position, Vector3.down * range, Color.green);

        // Check if the player has moved a significant distance since the last frame
        if (Vector3.Distance(lastPosition, transform.position) > movementThreshold)
        {
            isMoving = true; // Player is moving
        }
        else
        {
            isMoving = false; // Player is not moving
        }

        // Call Footstep if moving and cooldown allows
        if (isMoving)
        {
            Footstep();
            lastPosition = transform.position; // Update last position to the current position
        }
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

        // Echo effect handling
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
