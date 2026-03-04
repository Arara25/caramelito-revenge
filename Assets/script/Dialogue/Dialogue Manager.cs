using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue/UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public bool dialogueIsPlaying { get; private set; }
    private Story currentStory;
    public string NPCName;
    public string storySave;
    public bool choiceDialogue;
    private bool functionsBounded;
    public GameObject[] choices;
    public TextMeshProUGUI[] choicesText;
    public string lastNPC;
    private static DialogueManager _instance;

    //Variáveis que de controle do ink
    private int index;
    public static DialogueManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<DialogueManager>();
                if (_instance == null)
                {
                    GameObject DM = Instantiate(Resources.Load<GameObject>("Game Control/DialogueManager"));
                    _instance = DM.GetComponent<DialogueManager>();
                }

            }

            return _instance;
        }
    }
    void Start()
    {
        dialoguePanel = GameObject.FindGameObjectWithTag("DialoguePanel");
        dialogueText = dialoguePanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        for(int i = 0; i < dialoguePanel.transform.GetChild(1).childCount; i++)
        {
            choices[i] = dialoguePanel.transform.GetChild(1).GetChild(i).gameObject;
            choicesText[i] = choices[i].GetComponentInChildren<TextMeshProUGUI>();
        }
        PlayerPrefs.DeleteAll();
        functionsBounded = false;
        
    }

 
    void Update()
    {
        if (!dialogueIsPlaying) return;
        if (Input.GetKeyDown(KeyCode.Space)) ContinueStory();
    }

    public void EnterDialogue(TextAsset inkJSON, string NPC, DialogueTrigger NPCDialogueScript = null)
    {
        NPCName = NPC;
        currentStory = new Story(inkJSON.text);
        if (PlayerPrefs.HasKey(NPCName + "dialogue"))
        {
            
            index = PlayerPrefs.GetInt(NPCName + "dialogue");
            currentStory.variablesState["index"] = index;
            Debug.Log(PlayerPrefs.GetInt(NPCName + "dialogue"));
            currentStory.ChoosePathString("Guide");

        }
        lastNPC = NPC;
        BindExternalFunction(currentStory);

        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);
        
        ContinueStory();

    }

    public void ContinueStory()
    {
        
        if (currentStory.canContinue && !choiceDialogue)
        {
            dialogueText.text = currentStory.Continue();
            DisplayChoices();
            SaveDialogue();
        }
        else ExitDialogue();

    }

    public void ExitDialogue()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";
        choiceDialogue = false;
        UnbindExternalFunction(currentStory);
    }

    public void SaveDialogue()
    {
       
        if (!NPCName.Contains("Exit"))
        {
            storySave = currentStory.ToJson();
            PlayerPrefs.SetString(NPCName + "dialogue", storySave);
            PlayerPrefs.SetInt(NPCName + "dialogue", (int)currentStory.variablesState["index"]);
          
            
        }
    }

    public void BindExternalFunction(Story story)
    {
        //if (story.HasFunction("AddGun"))
        //{
            story.BindExternalFunction("AddGun", (string name) =>
            {
            EquipmentManager.Instance.AdicionarArma(name);
            });
            
       // }

    }

    public void UnbindExternalFunction(Story story)
    {
        story.UnbindExternalFunction("AddGun");
    }
    public void DisplayChoices()
    {
        List<Choice> currentChoices = currentStory.currentChoices;
        choiceDialogue = currentChoices.Count > 0 ? true : false;
    

        int index = 0;

       
        foreach (Choice choice in currentChoices)
        {
            choices[index].gameObject.SetActive(true);
            choicesText[index].text = choice.text;
            index++;
        }

        for (int i = index; i < choices.Length; i++)
        {
            choices[i].gameObject.SetActive(false);

        }

    }

    public void MakeChoice(int choiceIndex)
    {
        currentStory.ChooseChoiceIndex(choiceIndex);
        choiceDialogue = false;
        ContinueStory();
       

    }


}
