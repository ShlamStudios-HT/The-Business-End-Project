using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneSceneChange : MonoBehaviour
{
    public DialogueBox dialogueBox;  // Reference to the DialogueBox component

    void Start()
    {
        // Subscribe to the dialogue end event
        dialogueBox.OnDialogueEnded += ChangeScene;
    }

    void ChangeScene()
    {
        // Load the new scene when dialogue ends
        SceneManager.LoadScene("Level 0");
    }

    void OnDestroy()
    {
        // Unsubscribe from the event when this script is destroyed
        if (dialogueBox != null)
        {
            dialogueBox.OnDialogueEnded -= ChangeScene;
        }
    }
}
