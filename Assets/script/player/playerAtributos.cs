using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerAtributos : MonoBehaviour
{
    [Header("Config da vida")]
    public Slider slider;
    public int vidaMax;
    public int vidaAtual;

    
    

    // Start is called before the first frame update
    void Start()
    {
        vidaAtual = vidaMax;

        slider.maxValue = vidaMax; 
        slider.value = vidaAtual;

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void hitVida(int dano)
    {
        vidaAtual -= dano;
        GetComponent<DamageFlash>().Flash();
        if (vidaAtual < 0)
        {
            vidaAtual = 0;
            
        }

        slider.value = vidaAtual;

    }

    public void HealPlayer(int healAmount)
    {

         vidaAtual += healAmount;
        if (vidaAtual > vidaMax) vidaAtual = vidaMax;

        slider.value = vidaAtual;
    }

}
