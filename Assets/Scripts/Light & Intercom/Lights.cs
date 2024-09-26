using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lights : MonoBehaviour
{
    public Light lightObject;
    public Collider lightRadius;

    bool lightOn;
    private void Awake()
    {
        
        if(lightObject.enabled )
        {
            lightOn = true;
        }
        else
        {
            lightOn = false;
        }
    }

    //toggles a specific light on or off depending on what is happening with it
    public void toggleRoomLights()
    {
        if (lightOn)
        {
            lightObject.enabled = true;
            lightRadius.enabled = true;
        }
        else if(lightOn == false)
        {
            lightObject.enabled = false;
            lightRadius.enabled = false;
        }
    }
}
