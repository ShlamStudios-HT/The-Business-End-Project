using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static InventorySystem;

public class Door : MonoBehaviour
{
    public int DoorID;
    public int DoorName;
    public bool doorLock;

    //variables that may be needed in order to show the door is unlocked 
    public Rigidbody rb;
    public Sprite doorSprite;

    //doors make sound when unlocked
    public SoundEmitter soundEmitter;
    public void checkLock()
    {
        if(doorLock)
        {
            Debug.Log("Door is locked. Please grab key to "+DoorName+" to unlock.");

            //Show popup in dialogue that will tell players the door is locked
        }
    }

    
}
