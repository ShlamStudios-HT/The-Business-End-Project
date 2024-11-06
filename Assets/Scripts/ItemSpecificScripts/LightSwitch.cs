using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitch : MonoBehaviour, InteractInterface
{
    //the light object specifically hooked to this script
    public Lights lightObj;

    //lets players interact with the object tied with this script
    public void Interact(GameObject player)
    {
        lightObj.toggleRoomLights();
        Debug.Log("Lightswitch triggered");
    }
}
