using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutsceneImage : MonoBehaviour
{
    [SerializeField] private DialogueBox dialogueBox; // Reference to the DialogueBox script
    [SerializeField] private GameObject endImage; // Image to show after dialogue ends

    private bool imageActive = false;

    void Start()
    {
        // Ensure the image is initially inactive
        if (endImage != null)
        {
            endImage.SetActive(false);
        }
        else
        {
            Debug.LogError("End Image is not assigned!");
        }

        // Subscribe to the dialogue end event
        if (dialogueBox != null)
        {
            dialogueBox.OnDialogueEnded += ShowEndImage;
        }
        else
        {
            Debug.LogError("DialogueBox is not assigned!");
        }
    }

    void Update()
    {
        if (imageActive && Input.GetKeyDown(KeyCode.Space))
        {
            ToggleEndImage(false);
        }
    }

    private void ShowEndImage()
    {
        ToggleEndImage(true);
    }

    private void ToggleEndImage(bool isActive)
    {
        if (endImage != null)
        {
            endImage.SetActive(isActive);
            imageActive = isActive;

            if (isActive)
            {
                Debug.Log("End image is now visible.");
            }
            else
            {
                Debug.Log("End image is now hidden.");
            }
        }
    }

    void OnDestroy()
    {
        // Unsubscribe from the dialogue end event to avoid memory leaks
        if (dialogueBox != null)
        {
            dialogueBox.OnDialogueEnded -= ShowEndImage;
        }
    }
}
