using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealPlayer : MonoBehaviour
{
    public int healAmount;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        playerAtributos playerScript = collision.gameObject.GetComponent<playerAtributos>();
        if (playerScript != null)
        {
            playerScript.HealPlayer(healAmount);
            Destroy(gameObject);
        }
    }
}
