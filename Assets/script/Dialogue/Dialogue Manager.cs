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
    private bool choiceDialogue;
    private bool functionsBounded;
    public GameObject[] choices;
    public TextMeshProUGUI[] choicesText;

    private static DialogueManager _instance;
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

    public void EnterDialogue(TextAsset inkJSON, string NPC)
    {
        NPCName = NPC;  
        if (PlayerPrefs.HasKey(NPCName + "dialogue"))
        {
            
            currentStory.ChoosePathString("Guide");

        }else currentStory = new Story(inkJSON.text);
        BindExternalFunction(currentStory);

        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);
        ContinueStory();

    }

    public void ContinueStory()
    {
        
        if (currentStory.canContinue)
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
    }

    public void SaveDialogue()
    {
        Debug.Log(NPCName);
        if (!NPCName.Contains("Exit"))
        {
            storySave = currentStory.ToJson();
            PlayerPrefs.SetString(NPCName + "dialogue", storySave);
            
        }//checando se o objeto interagido é um NPC ou uma saida, se for um NPC salva o dialogo, se não, não
    }

    public void BindExternalFunction(Story story)
    {
        if (!functionsBounded)
        {
            story.BindExternalFunction("AddGun", (string name) =>
        {
            EquipmentManager.Instance.AdicionarArma(name);
            functionsBounded = true;
        });
            
        }
        
        
           
            
       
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
       
        ContinueStory();
       

    }


}
