using System.Collections.Specialized;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Hearing and Detection Settings")]
    public float hearingRange = 10f;       // How far the enemy can hear
    public float detectionRange = 8f;      // How far the enemy can see the player
    public float fieldOfView = 45f;        // The angle for player detection (FOV)
    public float moveSpeed = 3.5f;         // Movement speed toward the sound
    public int minimumSoundLevel = 3;     // Minimum sound level that the enemy can hear
    public float runAwaySpeed = 7f;       //runaway speed for lights

    [Header("Patrolling Settings")]
    public Transform[] patrolPoints;       // Array of patrol points
    private int currentPatrolIndex = 0;    // Current patrol point index
    public float patrolWaitTime = 2f;      // Wait time at each patrol point

    [Header("Memory Settings")]
    public float memoryDuration = 3f;  // Time the enemy remembers the player after losing sight
    private float timeSinceLastSeenPlayer = 0f;  // Timer to track how long since player was last seen
    private bool isChasingPlayer = false; // Track if the enemy is currently chasing the player

    [Header("Audio Settings")]
    public AudioSource audioSource;                 // Reference to the AudioSource component
    public AudioClip[] footstepClips;               // Array of footstep audio clips
    public float footstepInterval = 0.5f;           // Time between each footstep sound
    private float footstepTimer = 0f;               // Timer to track the interval between footstep sounds

    public AudioClip[] randomSoundBites;            // Array of random sound bite clips
    public float soundBiteInterval = 5f;            // Interval between random sound bites
    private float soundBiteTimer = 0f;              // Timer to track when to play a random sound bite

    [Header("Animation Values")]
    public float ActionCurrently = 0;
    public float lastdirection = 0;
    public Vector3 prevmove;
    public Animator animator;
 
    [Header("Other Settings")]
    public LayerMask playerLayer;          // Layer for the player
    public LayerMask obstructionLayer;     // Obstacles that block vision (walls, etc.)
    public Vector3 move;
    private Vector3 lastHeardPosition;
    private bool isMovingToSound = false;
    private int lastHeardSoundLevel = 0;   // Track the sound level of the last heard sound
    private NavMeshAgent agent;
    private Transform player;
    private float patrolTimer = 0f;        // Timer to track wait time at patrol points

    [Header("Light Interaction Settings")]
    private bool isInLight = false; // Track if the enemy is in a light zone

    private void Start()
    {
        prevmove = transform.position;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;

        audioSource = GetComponent<AudioSource>(); // Reference to the AudioSource

        Patrol();
        lastHeardPosition = Vector3.zero;
    }

    private void Update()
    {

        
        Vector3 move = transform.position - prevmove;
        prevmove = transform.position;
        if (move.x > 0)
        {
            animator.SetFloat("ActionCurrently",3);
            lastdirection = 0;
        }
        else if(move.x < 0)
        {
            animator.SetFloat("ActionCurrently", 2);
          
            lastdirection = 1;
        }
        else if(move.x == 0 && lastdirection == 0)
        {
            animator.SetFloat("ActionCurrently", 0);
  
        }
        else if (move.x == 0 && lastdirection == 1)
        {
            animator.SetFloat("ActionCurrently", 1);
          
        }

    




        // Prevent any action if the enemy is in the light
        if (isInLight)
        {
            // Run away from light if accidentally inside
            RunOutOfLight();
            return;
        }


        if (CanSeePlayer())
        {
            MoveToPlayer();
            timeSinceLastSeenPlayer = 0f;  // Reset the memory timer
            isChasingPlayer = true;        // Start chasing the player
        }
        else if (isChasingPlayer)
        {
            // Increment the time since the player was last seen
            timeSinceLastSeenPlayer += Time.deltaTime;

            // Keep chasing as long as we're within the memory duration
            if (timeSinceLastSeenPlayer <= memoryDuration)
            {
                MoveToPlayer(); // Keep chasing the player
            }
            else
            {
                // Stop chasing once memory time is up
                isChasingPlayer = false;
            }
        }
        else if (isMovingToSound)
        {
            MoveToSound();
        }
        else
        {
            Patrol();
        }

        PlayFootstepSounds(); // Call footstep sound handling
        PlayRandomSoundBites(); // Call random sound bite handling
    }



    // Play footstep sounds based on movement
    private void PlayFootstepSounds()
    {
        if (agent.velocity.magnitude > 0.1f && agent.remainingDistance > agent.stoppingDistance)
        {
            footstepTimer += Time.deltaTime;

            // If the timer exceeds the interval, play a footstep sound
            if (footstepTimer >= footstepInterval)
            {
                // Play a random footstep clip from the array
                if (footstepClips.Length > 0)
                {
                    int index = Random.Range(0, footstepClips.Length);
                    audioSource.PlayOneShot(footstepClips[index]);
                }

                footstepTimer = 0f; // Reset the timer
            }
        }
    }

    // Play random sound bites at intervals
    private void PlayRandomSoundBites()
    {
        soundBiteTimer += Time.deltaTime;

        // If the timer exceeds the interval, play a random sound bite
        if (soundBiteTimer >= soundBiteInterval)
        {
            if (randomSoundBites.Length > 0)
            {
                int index = Random.Range(0, randomSoundBites.Length);
                audioSource.PlayOneShot(randomSoundBites[index]);
            }

            soundBiteTimer = 0f; // Reset the timer
        }
    }




// Called when the enemy hears a sound
public void HearSound(Vector3 soundPosition, int soundLevel)
    {
        float distanceToSound = Vector3.Distance(transform.position, soundPosition);

        // Check if the sound is within hearing range and is loud enough
        if (distanceToSound <= hearingRange && soundLevel >= minimumSoundLevel)
        {
            // Prioritize louder sounds
            if (soundLevel > lastHeardSoundLevel)
            {
                //Debug.Log(name + " heard sound at " + soundPosition + " with sound level " + soundLevel);
                lastHeardPosition = soundPosition;
                lastHeardSoundLevel = soundLevel;
                isMovingToSound = true;
            }
        }
    }



    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameOverManager gameOverManager = FindObjectOfType<GameOverManager>();
            if (gameOverManager != null)
            {
                gameOverManager.TriggerGameOver();
            }
        }
    }


    // Trigger when entering a light zone
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Light"))
        {
            Debug.Log(name + " entered the light zone!");
            isInLight = true;  // Enemy is now in the light
        }
    }





    // Trigger when exiting a light zone
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Light"))
        {
            Debug.Log(name + " exited the light zone.");
            isInLight = false;  // Enemy is no longer in the light
            agent.speed = moveSpeed;  // Reset speed to normal
        }
    }



    // Run the enemy out of the lighted area
    private void RunOutOfLight()
    {
        // Stop other behaviors
        StopAllCoroutines();
        isChasingPlayer = false;
        isMovingToSound = false;

        // Get a direction to move away from the light source
        Vector3 runDirection = (transform.position - FindClosestLightPosition()).normalized;

        // Calculate a new position far enough from the light
        Vector3 runPosition = transform.position + runDirection * 10f;  // Run 10 units away from the light

        // Set this as the new destination
        agent.SetDestination(runPosition);

        // Debug for checking if the destination is set
        Debug.Log("Enemy running away to: " + runPosition);

        // Increase speed temporarily to escape
        agent.speed = moveSpeed * 2;
    }


    // Helper function to find the closest light source
    private Vector3 FindClosestLightPosition()
    {
        // Assuming the light object is tagged with "Light", find the closest light
        GameObject[] lights = GameObject.FindGameObjectsWithTag("Light");

        // Get the closest light object
        GameObject closestLight = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject light in lights)
        {
            float distance = Vector3.Distance(transform.position, light.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestLight = light;
            }
        }

        // Return the position of the closest light
        return closestLight != null ? closestLight.transform.position : Vector3.zero;
    }





    // Move the enemy toward the last heard sound position
    private void MoveToSound()
    {
        if (lastHeardPosition != Vector3.zero)
        {
            agent.SetDestination(lastHeardPosition);

            if (Vector3.Distance(transform.position, lastHeardPosition) <= agent.stoppingDistance)
            {
                Debug.Log(name + " reached the sound position.");
                isMovingToSound = false;
                lastHeardSoundLevel = 0; // Reset the sound level once the enemy reaches the sound
            }
        }
    }

    // Move toward the player if detected
    private void MoveToPlayer()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
            Debug.Log(name + " is chasing the player!");
        }
    }

    // Patrol between multiple points
    private void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        // Set the destination to the current patrol point
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);

        // Check if the enemy reached the patrol point
        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            patrolTimer += Time.deltaTime;

            // Wait at the patrol point before moving to the next one
            if (patrolTimer >= patrolWaitTime)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length; // Loop back to the first point
                patrolTimer = 0f;
            }
        }
    }

    // Check if the enemy can see the player
    private bool CanSeePlayer()
    {
        Collider[] playersInRange = Physics.OverlapSphere(transform.position, detectionRange, playerLayer);

        if (playersInRange.Length > 0)
        {
            player = playersInRange[0].transform;
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

            // Check if the player is within the enemy's field of view
            if (angleToPlayer < fieldOfView / 2)
            {
                // Check for obstructions between the enemy and the player
                if (!Physics.Raycast(transform.position, directionToPlayer, Vector3.Distance(transform.position, player.position), obstructionLayer))
                {
                    Debug.Log(name + " sees the player!");
                    return true;
                }
            }
        }
        return false;
    }

    // Draw gizmos to show the hearing range and detection range in the scene view
    private void OnDrawGizmosSelected()
    {
        // Draw hearing range
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, hearingRange);

        // Draw detection range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Draw field of view lines
        Vector3 fovLine1 = Quaternion.AngleAxis(fieldOfView / 2, transform.up) * transform.forward * detectionRange;
        Vector3 fovLine2 = Quaternion.AngleAxis(-fieldOfView / 2, transform.up) * transform.forward * detectionRange;

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, fovLine1);
        Gizmos.DrawRay(transform.position, fovLine2);
    }
}
