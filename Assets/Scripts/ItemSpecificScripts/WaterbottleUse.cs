using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    }

    public void Throw(int throwDir, Vector3 player)
    {
        Debug.Log("Waterbottle thrown!");

        body.AddRelativeForce(player.x * throwDir, player.y,player.z, ForceMode.Impulse);
        
    }
}
