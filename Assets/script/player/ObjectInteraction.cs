using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectInteraction : MonoBehaviour
{
    [Header("Componentes/Objetos")]
    public GameObject levelSelectorPanel;
    public GameObject ActionHint;

    private bool onInteractableArea;
    private string ObjectName;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        ActionHint.SetActive(onInteractableArea);
        if (onInteractableArea && Input.GetKeyDown(KeyCode.E))
        {
            switch (ObjectName)
            {
                case "LevelSelector":
                    levelSelectorPanel.SetActive(true);
                    break;
                case "AlleyExit":
                    LevelManager.instance.ChangeLevel("Alley");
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
