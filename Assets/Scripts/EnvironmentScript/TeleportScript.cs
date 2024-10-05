using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportScript : MonoBehaviour
{
    //input destination
    public Vector3 destination;
    public GameObject doorDestination;

    private void Awake()
    {
        if(destination == new Vector3(0,0, 0))
        {
            destination = doorDestination.transform.position;
        }
    }
}
