using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    private bool playerNear;
    [SerializeField] private TextAsset inkJSON;
    public Story NPCStory;
    public int storyIndex;
    public bool triggerOnStart;

    void Start()
    {
        playerNear = false;
        if (triggerOnStart) DialogueManager.Instance.EnterDialogue(inkJSON, this.gameObject.name, this);
    }

    // Update is called once per frame
    void Update()
    {
       
    
        {
            
        }
        if (playerNear)
        {
            if(Input.GetKeyDown(KeyCode.E) && !DialogueManager.Instance.dialogueIsPlaying)
            {
                DialogueManager.Instance.EnterDialogue(inkJSON,this.gameObject.name, this);
                
            }
        }
    }

    private void LateUpdate()
    {
        if (!triggerOnStart) return;
        DialogueManager.Instance.EnterDialogue(inkJSON, this.gameObject.name, this);
        triggerOnStart = false;
       
    
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player")) playerNear = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) playerNear = false;
    }
}
