using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueBox : MonoBehaviour
{
    public DialogueSegment[] DialogueSegments;
    [Space]
    public Image SpeakerFaceDisplay;
    public Image TextBoxBorder;
    public Image InnerTextBox;
    public Image SkipIndicator;
    [Space]
    public TextMeshProUGUI NameDisplay;
    public TextMeshProUGUI TextDisplay;
    [Space]
    public float TextSpeed;

    // Coordinates or bounds within which the player can start the dialogue
    public Vector3 allowedPosition;
    public float allowedRange = 1f; // Range within which the player must be to trigger dialogue

    private bool CanContinue;
    private int DialogueIndex;
    private bool dialogueStarted = false;  // Track if dialogue has started

    // Reference to the player GameObject
    public GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        // Disable UI elements at the start
        SetUIElementsActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        SkipIndicator.enabled = CanContinue;

        // Only allow dialogue to start if the player is within the allowed coordinates and presses space
        if (IsPlayerWithinRange() && Input.GetKeyDown(KeyCode.Space) && !dialogueStarted)
        {
            dialogueStarted = true;
            SetUIElementsActive(true); // Enable UI elements
            SetStyle(DialogueSegments[0].Speaker);
            StartCoroutine(PlayDialogue(DialogueSegments[0].Dialogue));
        }

        // Proceed to the next dialogue segment if space is pressed and the player can continue
        else if (Input.GetKeyDown(KeyCode.Space) && CanContinue && dialogueStarted)
        {
            DialogueIndex++;
            if (DialogueIndex == DialogueSegments.Length)
            {
                gameObject.SetActive(false);
                return;
            }
            SetStyle(DialogueSegments[DialogueIndex].Speaker);
            StartCoroutine(PlayDialogue(DialogueSegments[DialogueIndex].Dialogue));
        }
    }

    // Check if the player is within the allowed position range
    bool IsPlayerWithinRange()
    {
        if (player != null)
        {
            float distance = Vector3.Distance(player.transform.position, allowedPosition);
            return distance <= allowedRange;
        }
        return false;
    }

    void SetStyle(Subject Speaker)
    {
        if (Speaker.SubjectFace == null)
        {
            SpeakerFaceDisplay.color = new Color(0, 0, 0, 0); // Hide face if none
        }
        else
        {
            SpeakerFaceDisplay.sprite = Speaker.SubjectFace;
            SpeakerFaceDisplay.color = Color.white; // Show face
        }

        NameDisplay.SetText(Speaker.SubjectName);
    }

    IEnumerator PlayDialogue(string Dialogue)
    {
        CanContinue = false;
        TextDisplay.SetText(string.Empty);

        for (int i = 0; i < Dialogue.Length; i++)
        {
            TextDisplay.text += Dialogue[i];
            yield return new WaitForSeconds(1f / TextSpeed);
        }
        CanContinue = true;
    }

    // Method to enable or disable UI elements
    void SetUIElementsActive(bool isActive)
    {
        SpeakerFaceDisplay.gameObject.SetActive(isActive);
        TextBoxBorder.gameObject.SetActive(isActive);
        InnerTextBox.gameObject.SetActive(isActive);
        SkipIndicator.gameObject.SetActive(isActive);
        NameDisplay.gameObject.SetActive(isActive);
        TextDisplay.gameObject.SetActive(isActive);
    }
}

[System.Serializable]
public class DialogueSegment
{
    public string Dialogue;
    public Subject Speaker;
}








