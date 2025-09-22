using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class bulletEnemyScript : MonoBehaviour
{
    public int dano;

    public LayerMask playerMask;
    public LayerMask obstacleMask;

    private void Start()
    {
        Invoke("autoDestruction", 3);
    }

    private void FixedUpdate()
    {
        RaycastHit2D playerHit = Physics2D.Raycast(transform.position, transform.forward, .5f, playerMask);

        if (playerHit.collider != null)
        {
            playerAtributos playerAt = playerHit.collider.GetComponent<playerAtributos>();
            playerAt.hitVida(dano);
            playerAt.gameObject.GetComponent<DamageFlash>().Flash();
            autoDestruction();
        }

        RaycastHit2D obstacleHit = Physics2D.Raycast(transform.position, transform.forward, .5f, obstacleMask);
        if (obstacleHit.collider != null) autoDestruction();
    }


    /*private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Player")
        {
            coll.GetComponent<playerVida>().hitVida(dano);
            Destroy(gameObject);
        }
    }*/

    private void autoDestruction()
    {
        Destroy(gameObject);
    }
}
