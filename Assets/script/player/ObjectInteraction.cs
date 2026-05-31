using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ink.Runtime;

public class ObjectInteraction : MonoBehaviour
{
    [Header("Componentes/Objetos")]
    public GameObject canvas;
    public GameObject levelSelectorPanel;
    public GameObject ActionHint;
    public armaControle weaponScript;

    private bool onInteractableArea;
    private string ObjectName;

    void Start()
    {
        canvas = GameObject.Find("Canvas");
        weaponScript = GetComponent<armaControle>();
        levelSelectorPanel = canvas.transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        ActionHint.SetActive(onInteractableArea);
        if (onInteractableArea && Input.GetKeyDown(KeyCode.E))
        {
            switch (ObjectName)
            {
                case "LevelSelector Exit":
                    
                    if ( EquipmentManager.Instance.armas.Count <= 0)
                    {
                       
                        DialogueManager.Instance.EnterDialogue(Resources.Load<TextAsset>("Warnings/No Weapon Warning"), ObjectName);
                    }else levelSelectorPanel.SetActive(true);
                    break;
                case "AlleyExit": //Saida para a o sensei
                    LevelManager.instance.ChangeLevel("Alley");
                    break;
                case "LobbyExit": //saida para o apertamento
                    LevelManager.instance.ChangeLevel("Lobby");
                    break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
            onInteractableArea = true;
            ObjectName = collision.gameObject.name;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
            onInteractableArea = false;
            ObjectName = null;

        }
    }
}
