using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractDialogue : MonoBehaviour, InteractInterface
{
    public string dialogueLine;

    //script purely for interactive objects with dialogue
    public void Interact(GameObject player)
    {
        Debug.Log(dialogueLine);
        //feeds in description string 
        //player.GetComponent<Player>().dialogue.feedString(dialogueLine);
    }
}
