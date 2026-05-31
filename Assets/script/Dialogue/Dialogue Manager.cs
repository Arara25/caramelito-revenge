using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MovimentacaoPlayer;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue/UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public bool dialogueIsPlaying { get; private set; }
    public Story currentStory;
    public string NPCName;
    public string storySave;
    public bool choiceDialogue;
    private bool functionsBounded;
    public GameObject[] choices;
    public TextMeshProUGUI[] choicesText;
    public string lastNPC;
    private static DialogueManager _instance;
    
    //Retrato do personagem
    public Image portraitImage;
    public string characterName;
    Dictionary<string, Vector3> portraitSide = new Dictionary<string, Vector3>();
   
    //Dicionrio para controlar o lado do retrato


    //Variveis que de controle do ink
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
        if (dialoguePanel.transform.childCount > 2)
        {
            portraitImage = dialoguePanel.transform.GetChild(2).GetComponent<Image>();
        }
        else
        {
            portraitImage = null;
        }
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        for(int i = 0; i < dialoguePanel.transform.GetChild(1).childCount; i++)
        {
            choices[i] = dialoguePanel.transform.GetChild(1).GetChild(i).gameObject;
            choicesText[i] = choices[i].GetComponentInChildren<TextMeshProUGUI>();
        }
        PlayerPrefs.DeleteAll();
        functionsBounded = false;

        portraitSide.Add("left", new Vector3(751, 317, 0));
        portraitSide.Add("right", new Vector3(-751,317,0));

    }

 
    void Update()
    {
        Time.timeScale = dialogueIsPlaying ? 0 : 1;
        if (!dialogueIsPlaying) return;
        if (Input.GetKeyDown(KeyCode.Space) && !choiceDialogue) ContinueStory();
        if (portraitImage != null)
        {
            portraitImage.sprite = Resources.Load<Sprite>("Dialogue/dialogue_" + characterName);
        }
        //portraitImage.transform.localPosition = portraitSide[(string)currentStory.variablesState["side"]];


    }

    public void EnterDialogue(TextAsset inkJSON, string NPC, DialogueTrigger NPCDialogueScript = null)
    {
        
        NPCName = NPC;
        currentStory = new Story(inkJSON.text);
        if (PlayerPrefs.HasKey(NPCName + "dialogue"))
        {
            
            index = PlayerPrefs.GetInt(NPCName + "dialogue");
            currentStory.variablesState["index"] = index;
            currentStory.ChoosePathString("Guide");

        }
        lastNPC = NPC;

        
        BindExternalFunction(currentStory);


        dialogueIsPlaying = true;
      
        dialoguePanel.SetActive(true);

        if (portraitImage != null)
        {
            portraitImage.sprite = Resources.Load<Sprite>("Dialogue/dialogue_" + characterName);
            portraitImage.transform.localPosition = portraitSide[(string)currentStory.variablesState["side"]];
        }

        ContinueStory();

    }

    public void ContinueStory()
    {
       
        if (currentStory.canContinue && !choiceDialogue)
        {
            characterName = (string)currentStory.variablesState["portrait_name"];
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
