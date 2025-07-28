using System.Collections;
using System.Collections.Generic;
using Unity.Loading;
using UnityEngine;

public class EnemyATK : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D coli)
    {
        if (coli.tag == "Player")
        {
            coli.GetComponent<playerVida>().hitVida(GetComponentInParent<Enemy>().enemyOBJ.dano);
        }
    }
}
