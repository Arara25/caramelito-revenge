using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class latidoSkill : MonoBehaviour
{
    public float timerSkill;
    public float slowDown;
    public float costEst;
    private void Start()
    {
        Invoke("destruction",1f);
    }
    private void OnTriggerEnter2D(Collider2D coli)
    {
        if(coli.tag == "enemy")
        {
            coli.GetComponent<Enemy>().slowDown(timerSkill,slowDown);
        }
    }

    void destruction()
    {
        Destroy(gameObject);
    }
}
