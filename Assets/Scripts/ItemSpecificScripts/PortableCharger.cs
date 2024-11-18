using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static InventorySystem;

public class PortableCharger : MonoBehaviour, IUseEvent
{
    float batteryCharge = 1;
    public ItemObject chargerRef;
    public Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();   
        chargerRef = GetComponent<ItemObject>();
    }

    //this item cannot be thrown, there is no way to equip it to the throwing slot as of now
    public void Throw(int throwDir, Vector3 player)
    {
        //body.isKinematic = false; //allows physics to work on the item 
        //body.AddForce(player.x * 17, player.y * 2, player.z * 17, ForceMode.Impulse);
        //current.Remove(chargerRef.referenceItem);
    }

    public void Use()
    {
        Player player = GameObject.FindGameObjectWithTag("Player").gameObject.GetComponent<Player>();
        player.phoneFlashlight.GetComponent<Flashlight>().rechargeLight(batteryCharge);
        current.Remove(chargerRef.referenceItem);
        Destroy(this.gameObject);
    }
}
