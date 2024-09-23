using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lights : MonoBehaviour
{
    public Light lightObject;
    public Collider lightRadius;

    private void Awake()
    {
        lightObject = GetComponent<Light>();
        lightRadius = GetComponent<Collider>();
    }
}
