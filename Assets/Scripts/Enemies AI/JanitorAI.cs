using UnityEngine;
using UnityEngine.AI;

public class JanitorAI : MonoBehaviour
{
    [Header("Janitor Settings")]
    public float detectionRange = 15f;         // Range at which the Janitor detects the player
    public float lightInteractionRange = 5f;   // Range within which the Janitor will turn off lights
    public float avoidPlayerRange = 3f;        // Distance at which the Janitor will avoid the player
    public float moveSpeed = 3f;               // Speed of the Janitor when moving

    [Header("Other Settings")]
    public LayerMask playerLayer;              // Layer mask for the player
    public LayerMask lightLayer;               // Layer mask for lights
    public LayerMask obstructionLayer;         // Obstacles that block vision

    private NavMeshAgent agent;
    private Transform player;
    private Vector3 lastPosition;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
    }

    private void Update()
    {
        // Try to detect the player
        if (DetectPlayer())
        {
            // Light interaction when close enough to lights
            InteractWithNearbyLights();

            // Avoidance behavior
            if (Vector3.Distance(transform.position, player.position) <= avoidPlayerRange)
            {
                AvoidPlayer();
            }
            else
            {
                // If the player is in range but not too close, move nearby but avoid directly facing them
                StayNearPlayer();
            }
        }
        else
        {
            // Random movement if the player is not detected
            Wander();
        }
    }

    private bool DetectPlayer()
    {
        Collider[] playersInRange = Physics.OverlapSphere(transform.position, detectionRange, playerLayer);

        if (playersInRange.Length > 0)
        {
            player = playersInRange[0].transform;
            return true;
        }

        player = null;
        return false;
    }

    private void InteractWithNearbyLights()
    {
        // Find nearby lights within the light interaction range
        Collider[] lightsInRange = Physics.OverlapSphere(transform.position, lightInteractionRange, lightLayer);

        foreach (Collider lightCollider in lightsInRange)
        {
            // Turn off each light within range
            Light light = lightCollider.GetComponent<Light>();
            if (light && light.enabled)
            {
                light.enabled = false;
                Debug.Log("Janitor turned off a light!");
            }
        }
    }

    private void AvoidPlayer()
    {
        // Move in the opposite direction from the player to avoid them
        Vector3 avoidDirection = (transform.position - player.position).normalized;
        Vector3 newTarget = transform.position + avoidDirection * avoidPlayerRange;

        agent.SetDestination(newTarget);
    }

    private void StayNearPlayer()
    {
        // Stay at a distance, repositioning dynamically while avoiding direct contact with the player
        Vector3 offset = new Vector3(Random.Range(-5, 5), 0, Random.Range(-5, 5));
        Vector3 targetPosition = player.position + offset;

        // Set a new destination only if the player has moved significantly
        if (Vector3.Distance(lastPosition, player.position) > 1f)
        {
            agent.SetDestination(targetPosition);
            lastPosition = player.position;
        }
    }

    private void Wander()
    {
        // If the Janitor has no specific behavior to execute, it can wander randomly around the level
        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            Vector3 randomDirection = Random.insideUnitSphere * 10f;
            randomDirection += transform.position;

            NavMeshHit navHit;
            if (NavMesh.SamplePosition(randomDirection, out navHit, 10f, NavMesh.AllAreas))
            {
                agent.SetDestination(navHit.position);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Draw light interaction range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, lightInteractionRange);

        // Draw avoid player range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, avoidPlayerRange);
    }
}
