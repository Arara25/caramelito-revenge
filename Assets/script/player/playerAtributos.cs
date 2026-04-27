using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class playerAtributos : MonoBehaviour
{
    [Header("Config da vida")]
    public Slider slider;
    public int _hp;
    public int vidaAtual;

    [Header("Atributos")]
    public int  _defesa, _dano;
    public float _mp;
    public float _velocidade;

    [Header("Skill_Ativas")]
    public int _dash, _latido;

    [Header("Skill_Points")]
    public int _skillpoints;


    public bool Dash => _dash > 0;
    public bool Latido => _latido > 0;


    public UnityAction OnSkillPointChanged;




    // Start is called before the first frame update
    void Start()
    {
        vidaAtual = _hp;

        slider.maxValue = _hp; 
        slider.value = vidaAtual;

        _skillpoints = 10;
        
    }

    // Update is called once per frame
    void Update()
    {
        //slider.value = vidaAtual;
    }

    public void hitVida(int dano)
    {
        vidaAtual -= dano;
        GetComponent<DamageFlash>().Flash();
        if (vidaAtual < 0)
        {
            vidaAtual = 0;
            
        }

        

    }

    public void HealPlayer(int healAmount)
    {

         vidaAtual += healAmount;
        if (vidaAtual > _hp) vidaAtual = _hp;

      
    }

    public void GainSkillPoint()
    {
        _skillpoints++;
        OnSkillPointChanged?.Invoke();
    }
}
