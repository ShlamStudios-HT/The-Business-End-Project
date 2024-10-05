using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lights : MonoBehaviour
{
    public GameObject lightbulb;

    bool lightOn;
    private void Awake()
    {
        
        if(lightbulb.active == true)
        {
            lightOn = true;
        }
        else
        {
            lightOn = false;
        }
    }

    private void Update()
    {
        if (lightOn)
        {
            lightbulb.SetActive(true);
        }
        else
        {
            lightbulb.SetActive(false);
        }
    }

    //toggles a specific light on or off depending on what is happening with it
    public void toggleRoomLights()
    {
        if (lightOn)
        {
          lightOn = !lightOn;
        }
        else if(lightOn == false)
        {
            lightOn = true;
        }
    }
}
