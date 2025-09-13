using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class bulletEnemyScript : MonoBehaviour
{
    public int dano;

    public LayerMask playerMask;
    public LayerMask obstacleMask;

    private void Start()
    {
        dano = 2;
        Invoke("autoDestruction", 5);
    }

    private void FixedUpdate()
    {
        RaycastHit2D playerHit = Physics2D.Raycast(transform.position, transform.forward, .5f, playerMask);

        if (playerHit.collider != null)
        {
            playerVida player = playerHit.collider.GetComponent<playerVida>();
            player.hitVida(dano);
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
