using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class bulletScript : MonoBehaviour
{
    public int dano;
    public LayerMask enemyMask;
    public LayerMask obstacleMask;
    private void Start()
    {
        Invoke("autoDestruction", 5);
    }

    private void FixedUpdate()
    {
        RaycastHit2D enemyHit = Physics2D.Raycast(transform.position, transform.forward, .5f, enemyMask);
        
        if (enemyHit.collider != null)
        {
            Enemy enemy = enemyHit.collider.GetComponent<Enemy>();
            enemy.vidaManager(dano);
            enemy.gameObject.GetComponent<DamageFlash>().Flash();
            autoDestruction();
        }

        RaycastHit2D obstacleHit = Physics2D.Raycast(transform.position, transform.forward, .5f, obstacleMask);
           if(obstacleHit.collider != null) autoDestruction();
        

    }




    /*private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "enemy")
        {
            coll.GetComponent<Enemy>().vidaManager(dano);
            Destroy(gameObject);
        }
    }*/



    private void autoDestruction()
    {
        Destroy(gameObject);
    }
}
