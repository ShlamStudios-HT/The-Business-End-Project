using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static InventorySystem;

public class WaterbottleUse : MonoBehaviour, IUseEvent
{
    public Rigidbody body;
    public SpriteRenderer sRenderer; //for the breaking animation that plays
    public Sprite[] sprites;
    

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        sRenderer = GetComponent<SpriteRenderer>();
    }
    public void Use()
    {
        Debug.Log("Waterbottle used!");
        current.inventory.Remove(this.GetComponent<InventoryItem>());
    }


    public void Throw(int throwDir, Vector3 player)
    {
        Debug.Log("Waterbottle thrown!");
        body.isKinematic = false; //allows physics to work on the item 
        body.AddForce(player.x * throwDir *2, player.y,player.z *throwDir*2, ForceMode.Impulse);

        
    }

    public void OnCollisionEnter(Collision collision)
    {
        //put sound emitter here too
        if(collision.gameObject.CompareTag("Floors"))
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        //add a reaction to when it collides with the enemies on fire (may use tag system or something else)
    }
}
