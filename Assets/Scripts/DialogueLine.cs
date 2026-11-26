using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class DialogueLine
{


    // This class is a data structure so I can store and load individual lines of dialogue when I need them. 
    public string SpeakerName;

    [TextArea(3,5)]

    public string DialogueText;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
