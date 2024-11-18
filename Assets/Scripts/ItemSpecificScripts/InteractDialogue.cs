using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractDialogue : MonoBehaviour, InteractInterface
{
    public float cooldown;
    bool canInteract = true;
    public string dialogueLine;

    //script purely for interactive objects with dialogue
    public void Interact(GameObject player)
    {
        Debug.Log(dialogueLine);
        //feeds in description string 
        if(canInteract)
        {
            player.GetComponent<Player>().dialogue.addDialogueSegments(dialogueLine);
            cooldown = 0;
            canInteract = false;
        }
    }

    void Update()
    {
        if(canInteract == false)
        {
            cooldown += Time.deltaTime;
        }
        if(cooldown >= 10)
        {
            canInteract = true;
        }
    }
}
