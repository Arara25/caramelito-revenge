using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeScript : MonoBehaviour
{
    public int dano;
    private float damageCooldown;
    void Start()
    {
        dano = 1;
    }

    // Update is called once per frame
    void Update()
    {
        damageCooldown -= Time.deltaTime;
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy != null)
        {
            if (damageCooldown < 0)
            {
                enemy.vidaManager(dano);
                enemy.gameObject.GetComponent<DamageFlash>().Flash();
                damageCooldown = .2f;
            }

        }
    }
}
