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

    private bool CanContinue;
    private int DialogueIndex;
    // Start is called before the first frame update
    void Start()
    {
        SetStyle(DialogueSegments[0].Speaker);
        StartCoroutine(PlayDialogue(DialogueSegments[0].Dialogue));
    }

    // Update is called once per frame
    void Update()
    {
        SkipIndicator.enabled = CanContinue;
        if (Input.GetKeyDown(KeyCode.Space) && CanContinue)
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

    void SetStyle(Subject Speaker)
    {
        if (Speaker.SubjectFace == null)
        {
            SpeakerFaceDisplay.color = new Color(0, 0, 0, 0);
        } else
        {
            SpeakerFaceDisplay.sprite = Speaker.SubjectFace;
            SpeakerFaceDisplay.color = Color.white;
        }
        TextBoxBorder.color = Speaker.BorderColor;
        InnerTextBox.color = Speaker.InnerColor;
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
}
[System.Serializable]
public class DialogueSegment
{
    public string Dialogue;
    public Subject Speaker;
}
