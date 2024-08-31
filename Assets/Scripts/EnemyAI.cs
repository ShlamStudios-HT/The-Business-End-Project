using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public float hearingRange = 10f;
    public int responseThreshold = 3;
    public float speed = 3.5f;

    private NavMeshAgent navMeshAgent;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        SoundManager.Instance.RegisterEnemy(this);
    }

    // Method called when the enemy hears a sound
    public void OnSoundHeard(Vector3 soundPosition, int soundLevel)
    {
        // Check if the sound level meets the response threshold
        if (soundLevel >= responseThreshold)
        {
            // Check if the sound is within hearing range
            if (Vector3.Distance(transform.position, soundPosition) <= hearingRange)
            {
                // Move towards the sound position
                navMeshAgent.SetDestination(soundPosition);
            }
        }
    }
}
