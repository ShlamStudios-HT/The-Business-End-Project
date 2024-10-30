using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HangedManEnemy : MonoBehaviour
{
    public float detectionRadius = 5f; // Distance at which the player triggers the scream buildup
    public float screamDelay = 3f; // Time in seconds before the scream happens
    public int screamSoundLevel = 5; // Sound level for the loud scream (to attract other enemies)
    public AudioClip screamBuildUpClip; // Sound clip for the buildup
    public AudioClip screamClip; // Sound clip for the loud scream

    private Transform player;
    public GameObject players1;
    private bool isPlayerNearby = false;
    private bool isScreaming = false;
    private bool hasScreamed = false; // Prevent scream from playing multiple times
    private AudioSource audioSource;
    private float screamTimer = 0f;
 

    private void Start()
    {

        players1 = GameObject.FindWithTag("Player");// Find the player in the scene
        player = players1.transform;
        audioSource = GetComponent<AudioSource>();

    }

    private void Update()
    {
        CheckPlayerDistance();

        if (isPlayerNearby && !isScreaming && !hasScreamed)
        {
            StartScream();
        }
        else if (isScreaming)
        {
            ScreamBuildUp();
        }
    }

    // Check the distance between the player and the hanged man
    private void CheckPlayerDistance()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance <= detectionRadius)
            {
                isPlayerNearby = true;
            }
            else
            {
                ResetScream();
            }
        }
    }

    // Begin the scream buildup
    private void StartScream()
    {
        isScreaming = true;
        screamTimer = 0f;
        audioSource.clip = screamBuildUpClip;
        audioSource.Play();
    }

    // The scream buildup timer and final scream
    private void ScreamBuildUp()
    {
        screamTimer += Time.deltaTime;

        // Debugging the scream timer
        Debug.Log("Scream Timer: " + screamTimer);

        // Once the timer hits the screamDelay, let out the loud scream
        if (screamTimer >= screamDelay && !hasScreamed)
        {
            Debug.Log("Triggering the loud scream now!");
            Scream();
        }
    }

    // Emit the loud scream
    private void Scream()
    {
        // Set the hasScreamed flag to true to prevent multiple scream plays
        hasScreamed = true;

        // Stop any previous sound
        audioSource.Stop();

        // Assign the loud scream audio clip and play it once
        if (screamClip != null)
        {
            audioSource.clip = screamClip;
            audioSource.Play();
            Debug.Log("Loud scream is playing");
        }
        else
        {
            Debug.LogError("Scream clip is missing!");
        }

        // Emit sound for other enemies.
        SoundManager.Instance.MakeSound(transform.position, screamSoundLevel);

        // You can choose to reset the scream state after the scream finishes
        isScreaming = false;
    }

    // Reset scream when the player leaves the detection area
    private void ResetScream()
    {
        isPlayerNearby = false;
        isScreaming = false;
        hasScreamed = false; // Allow the scream to reset when player leaves and returns
        screamTimer = 0f;
        audioSource.Stop();
    }

    //Visualize detection radius in the editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
