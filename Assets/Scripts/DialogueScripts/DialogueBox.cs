using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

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

    public Vector3 allowedPosition;
    public float allowedRange = 1f;
    public bool cutscene;
    private bool CanContinue;
    private int DialogueIndex;
    private bool dialogueStarted = false;
    private bool isTyping = false;

    public bool sceneChange = false;
    public Image CutsceneImage;
    public GameObject player;

    public bool isItem;
    public Transform allowedPosTransform;

    public delegate void DialogueEnded();
    public event DialogueEnded OnDialogueEnded;

    void Start()
    {
        SetUIElementsActive(false);
        player = GameObject.FindWithTag("Player");  
        if (allowedPosTransform != null)
        {
            allowedPosition = allowedPosTransform.position;
        }
        if (player == null)
        {
            Debug.LogWarning("Player object not found in the scene. Make sure the player has the correct tag or component.");
        }

        if (cutscene && IsPlayerWithinRange())
        {
            dialogueStarted = true;
            DialogueIndex = 0;
            SetUIElementsActive(true);
            SetStyle(DialogueSegments[DialogueIndex].Speaker);
            StartCoroutine(PlayDialogue(DialogueSegments[DialogueIndex].Dialogue));
        }
    }

    void Update()
    {
        SkipIndicator.enabled = CanContinue;

        if (IsPlayerWithinRange())
        {
            Debug.Log("Player is within range.");
        }

        if (IsPlayerWithinRange() && Input.GetKeyDown(KeyCode.Space) && !dialogueStarted && !isItem)
        {
            Debug.Log("Starting dialogue...");
            dialogueStarted = true;
            DialogueIndex = 0;
            SetUIElementsActive(true);
            SetStyle(DialogueSegments[DialogueIndex].Speaker);
            StartCoroutine(PlayDialogue(DialogueSegments[DialogueIndex].Dialogue));
        }
        else if (Input.GetKeyDown(KeyCode.Space) && CanContinue && dialogueStarted && !isTyping)
        {
            DialogueIndex++;
            if (DialogueIndex >= DialogueSegments.Length)
            {
                EndDialogue();
                return;
            }
            SetStyle(DialogueSegments[DialogueIndex].Speaker);
            StartCoroutine(PlayDialogue(DialogueSegments[DialogueIndex].Dialogue));
        }
        
        else if (Input.GetKeyDown(KeyCode.Space) && isTyping)
        {
            StopAllCoroutines();
            TextDisplay.text = DialogueSegments[DialogueIndex].Dialogue;
            isTyping = false;
            CanContinue = true;
        }
    }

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
            SpeakerFaceDisplay.color = new Color(0, 0, 0, 0);
        }
        else
        {
            SpeakerFaceDisplay.sprite = Speaker.SubjectFace;
            SpeakerFaceDisplay.color = Color.white;
        }

        NameDisplay.SetText(Speaker.SubjectName);
    }

    IEnumerator PlayDialogue(string Dialogue)
    {
        //InputManager.inputManager.playerManager.actions.FindActionMap("Gameplay").Disable();
        Player player = FindAnyObjectByType<Player>();
        player.playerControls.Gameplay.Disable();

        CanContinue = false;
        isTyping = true;
        TextDisplay.SetText(string.Empty);
        for (int i = 0; i < Dialogue.Length; i++)
        {
            TextDisplay.text += Dialogue[i];
            yield return new WaitForSeconds(1f / TextSpeed);
        }

        isTyping = false;
        CanContinue = true;
    }

    void SetUIElementsActive(bool isActive)
    {
        SpeakerFaceDisplay.gameObject.SetActive(isActive);
        TextBoxBorder.gameObject.SetActive(isActive);
        InnerTextBox.gameObject.SetActive(isActive);
        SkipIndicator.gameObject.SetActive(isActive);
        NameDisplay.gameObject.SetActive(isActive);
        TextDisplay.gameObject.SetActive(isActive);
    }

    void EndDialogue()
    {
        SetUIElementsActive(false);
        dialogueStarted = false;

        OnDialogueEnded?.Invoke();
        //InputManager.inputManager.playerManager.actions.FindActionMap("Gameplay").Enable();
        InputManager.inputManager.playerManager.Gameplay.Enable();

        if (cutscene && sceneChange == true)
        {
            CutsceneSceneChange.Instance.ChangeScene("Level 0");
        }
    }

    public void addDialogueSegments(string line)
    {
        DialogueSegments[0].Dialogue = line;
        dialogueStarted = true;
        DialogueIndex = 0;
        SetUIElementsActive(true);
        SetStyle(DialogueSegments[DialogueIndex].Speaker);
        StartCoroutine(PlayDialogue(DialogueSegments[DialogueIndex].Dialogue));
    }
}

[System.Serializable]
public class DialogueSegment
{
    public string Dialogue;
    public Subject Speaker;
}














