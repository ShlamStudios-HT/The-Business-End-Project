using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteScript : MonoBehaviour, IUseEvent
{
    public string noteContent;
    public DialogueBox dialogueBox;


    public void Use()
    {
        dialogueBox.cutscene = true;
        dialogueBox.DialogueSegments[0].Dialogue = noteContent;
    }

    public void Throw(int i, Vector3 player)
    {
        Debug.Log("You cannot throw this item. ");

    }

}
