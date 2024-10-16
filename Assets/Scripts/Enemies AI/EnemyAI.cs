using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Hearing and Detection Settings")]
    public float hearingRange = 10f;       // How far the enemy can hear
    public float detectionRange = 8f;      // How far the enemy can see the player
    public float fieldOfView = 45f;        // The angle for player detection (FOV)
    public float moveSpeed = 3.5f;         // Movement speed toward the sound
    public int minimumSoundLevel = 3;      // Minimum sound level that the enemy can hear

    [Header("Patrolling Settings")]
    public Transform[] patrolPoints;       // Array of patrol points
    private int currentPatrolIndex = 0;    // Current patrol point index
    public float patrolWaitTime = 2f;      // Wait time at each patrol point

    [Header("Memory Settings")]
    public float memoryDuration = 3f;  // Time the enemy remembers the player after losing sight
    private float timeSinceLastSeenPlayer = 0f;  // Timer to track how long since player was last seen
    private bool isChasingPlayer = false; // Track if the enemy is currently chasing the player


    [Header("Other Settings")]
    public LayerMask playerLayer;          // Layer for the player
    public LayerMask obstructionLayer;     // Obstacles that block vision (walls, etc.)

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
        agent = GetComponent<NavMeshAgent>();
        lastHeardPosition = Vector3.zero;
    }

    private void Update()
    {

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
                Debug.Log(name + " heard sound at " + soundPosition + " with sound level " + soundLevel);
                lastHeardPosition = soundPosition;
                lastHeardSoundLevel = soundLevel;
                isMovingToSound = true;
            }
        }
    }


    // Trigger when entering a light zone
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Light"))
        {
            // Ensure the light is on
            Lights lightScript = other.gameObject.GetComponent<Lights>();
            if (lightScript != null && lightScript.lightbulb.activeSelf)
            {
                isInLight = true;
                isChasingPlayer = false;
                Debug.Log(name + " entered a light zone and is running away!");
                RunOutOfLight();
            }
        }
    }


    // Trigger when exiting a light zone
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Light"))
        {
            isInLight = false;
            Debug.Log(name + " exited the light zone.");
        }
    }


    // Run the enemy out of the lighted area
    private void RunOutOfLight()
    {
        // Move the enemy to a point outside the light zone in a random direction
        Vector3 runDirection = (transform.position - agent.destination).normalized;
        Vector3 runPosition = transform.position + runDirection * 5f; // Adjust distance as needed
        agent.SetDestination(runPosition);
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
