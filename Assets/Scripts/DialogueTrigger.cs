using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Blame - Kent Again
public class DialogueTrigger : MonoBehaviour
{

    // in-editor menus like used in DialogueBox
    [Header("Dialogue")]
    [SerializeField] private List<DialogueLine> dialogueLines;

    [Header("Settings")]
    [SerializeField] private bool PlayOnce = true;
    
    // store whether this dialogue has been played or not. 
    private bool Played;
    
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // don't play if we're not the player
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // don't play if it's an already played once-off
        if (PlayOnce && Played)
        {
            return;
        }

        // find the appropriate box by object type
        // return with debug if you can't find it
        DialogueBox dialogueBox = FindObjectOfType<DialogueBox>(true);
        if (dialogueBox == null)
        {
            Debug.LogWarning("DialogueTrigger: no DialogueBox found in the scene.");
            return;
        }

        dialogueBox.OpenDialogue(dialogueLines);
        Played = true;
    }
}
