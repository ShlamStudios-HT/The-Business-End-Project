using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static InventorySystem;

public class WaterbottleUse : MonoBehaviour, IUseEvent
{
    public Rigidbody body;
    public SpriteRenderer sRenderer; //for the breaking animation that plays
    public Sprite[] sprites;
    public ItemObject waterBottleRef;

    public DialogueBox dBox;
    
    public SoundEmitter soundEmitter;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        sRenderer = GetComponent<SpriteRenderer>();
        waterBottleRef = this.GetComponent<ItemObject>();
        soundEmitter = this.GetComponent<SoundEmitter>();
        if(dBox != null )
        {
            dBox.allowedPosition = this.transform.position;
        }
    }
    public void Use()
    {
        //item needs to use its function first before it can be destroyed due to the fact that by "Using the waterbottle" players are equipping it for throwing
        Debug.Log("Waterbottle used!");
        //sets waterbottle as eqipped throwing item
        Player player = GameObject.FindGameObjectWithTag("Player").gameObject.GetComponent<Player>(); 
        player.equipedItemNum = waterBottleRef.referenceItem;
        //soundEmitter.EmitSound();
        Destroy(this.gameObject); 
        
    }


    public void Throw(int throwDir, Vector3 player)
    {
        Debug.Log("Waterbottle thrown!");
        body.isKinematic = false; //allows physics to work on the item 
        body.AddForce(player.x *15, player.y*2,player.z *15, ForceMode.Impulse);
        current.Remove(waterBottleRef.referenceItem);


    }

    public void OnCollisionEnter(Collision collision)
    {
        //put sound emitter here too
        if(collision.gameObject.CompareTag("Floors"))
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true; //keep this until the script for shattering objects works or is implemented
            //add a way to not pick it up when it is shattered here

            //add sprite change into shattered glass here

            soundEmitter.EmitSound();
        }

        //add a reaction to when it collides with the enemies on fire (may use tag system or something else)
    }
}
