using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteScript : MonoBehaviour, IUseEvent
{
    public string noteContent;


    public void Use()
    {
        FindAnyObjectByType<Player>().GetComponent<Player>().dialogue.addDialogueSegments(noteContent);
    }

    public void Throw(int i, Vector3 player)
    {
        Debug.Log("You cannot throw this item. ");

    }

}
