using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimCamera : MonoBehaviour
{
    //lerping variables for smooth camera transitioning
    public Transform camTarget;
    public float pLerp = 0.02f;
    public float rLerp = 0.01f;

    public Vector3 savedTransform;
    public bool aimMode = false;

    // Start is called before the first frame update
    void Start()
    {
        savedTransform = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
