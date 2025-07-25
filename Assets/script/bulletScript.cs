using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class bulletScript : MonoBehaviour
{
    public int dano;
    private void Start()
    {
        Invoke("autoDestruction", 5);
    }
    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "enemy")
        {
            coll.GetComponent<Enemy>().vidaManager(dano);
            Destroy(gameObject);
        }
    }

    private void autoDestruction()
    {
        Destroy(gameObject);
    }
}
