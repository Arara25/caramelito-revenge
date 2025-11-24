using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ink.Runtime;

public class ObjectInteraction : MonoBehaviour
{
    [Header("Componentes/Objetos")]
    public GameObject levelSelectorPanel;
    public GameObject ActionHint;
    public armaControle weaponScript;

    private bool onInteractableArea;
    private string ObjectName;

    void Start()
    {
        weaponScript = GetComponent<armaControle>();
        levelSelectorPanel = GameObject.Find("LevelSelector Exit");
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
                case "AlleyExit":
                    LevelManager.instance.ChangeLevel("Alley");
                    break;
                case "LobbyExit":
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
