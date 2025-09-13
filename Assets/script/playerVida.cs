using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerVida : MonoBehaviour
{
    public float vidaBase;
    public float vida;


    void Start()
    {
        vida = vidaBase;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void hitVida(float dano)
    {
        vida -= dano;
    }
}
