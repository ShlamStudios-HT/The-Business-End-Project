using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] private Transform currentRespawnPoint; // The current respawn point
    [SerializeField] private Transform defaultRespawnPoint; // The default respawn point if no triggers are passed

    private void Start()
    {
        // If no respawn point is set, use the default
        if (currentRespawnPoint == null)
        {
            currentRespawnPoint = defaultRespawnPoint;
        }
    }

    public void UpdateRespawnPoint(Transform newRespawnPoint)
    {
        // Update the respawn point to a new one
        currentRespawnPoint = newRespawnPoint;
        Debug.Log("Respawn point updated!");
    }

    public Transform GetRespawnPoint()
    {
        // Return the current respawn point
        return currentRespawnPoint;
    }
}
