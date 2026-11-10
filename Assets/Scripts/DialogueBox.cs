using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// BLAME - Kent and his ability to read unity documentation and google things effectively

public class DialogueBox : MonoBehaviour
{
    
    // private variables for the dialogue list, the current line, and whether we're open
    private List<DialogueLine> DialogueLines;
    private int CurrentLineIndex;
    private bool Open;

    // public over-shadow for the open bool
    public bool OpenPublic => Open;

    // Had to look this one up. I think this lets me fill out the editor UI?
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Input")]
    [SerializeField] private KeyCode advanceKey = KeyCode.E;

    // Start is called before the first frame update
    void Start()
    {
        // close dialogue on start up to make sure nothing is showing
        CloseDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        // check the dialogue state on each update
        // do nothing if we're not open
        if (!OpenPublic)
        {
            return;
        }

        // if we're open, check for player input
        if (Input.GetKeyDown(advanceKey))
        {
            AdvanceDialogue();
        }
    }

    public void OpenDialogue(List<DialogueLine> lines)
    {
        // don't open if one is already open, or doesn't exist.
        if (OpenPublic || lines == null || lines.Count == 0)
        {
            return;
        }
        
        // default states
        DialogueLines = lines;
        CurrentLineIndex = 0;
        OpenPublic = true;

        // activate the panel
        dialoguePanel.SetActive(true);

        // display first or next line
        DisplayCurrentLine();




    }

    private void AdvanceDialogue()
    {
        // itterate through list
        CurrentLineIndex++;

        // close if we reach the end
        if (CurrentLineIndex >= DialogueLines.Count)
        {
            CloseDialogue();
            return;
        }

        // show next line
        DisplayCurrentLine();

    }

    private void DisplayCurrentLine()
    {
        // show item in list
        DialogueLine currentline = DialogueLines[CurrentLineIndex];

        speakerNameText.text = currentline.speakerName;
        dialoguetext.text = currentLine.dialoguetext;

    }

    public void CloseDialogue()
    {
        // close list
        OpenPublic = false;

        // hide panel as long as it exists
        if (dialoguePanel != null)
        {
            Dialoguepanel.SetActive(false);
        }

    }


}
