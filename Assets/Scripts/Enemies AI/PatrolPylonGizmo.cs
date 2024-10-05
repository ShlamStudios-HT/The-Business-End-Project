using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolPylonGizmo : MonoBehaviour
{
    public Color gizmoColor = Color.cyan; // Color for the gizmo
    public float gizmoRadius = 0.5f;      // Radius for the gizmo sphere

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius); // Draw a sphere at the pylon's position
    }
}
