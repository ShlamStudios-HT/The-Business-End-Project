using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static InventorySystem;

public class Key : MonoBehaviour, IUseEvent
{
    public int keyID;
    public string DoorName;

    public void Use()
    {
        //raycast in front of player
        //check if collider is of a Door Object with Door Script
        //Check Door script if the keyID and DoorName are a match 
        //If match open the door
    }

    public void Throw(int i, Vector3 p)
    {
        //make a popup for when players are not able to throw something
        Debug.Log("cannot throw this item");
    }
}
