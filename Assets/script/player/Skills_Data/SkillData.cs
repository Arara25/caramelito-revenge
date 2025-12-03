using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SkillEffect
{
    _Aumentar_Vida, 
    _Aumentar_Estamina
}

public enum SkillClass
{
    Verde, Vermelho, Azul
}


[CreateAssetMenu(fileName = "Nova Skill", menuName = "Skill Tree/Skill Passiva")]
public class SkillData : ScriptableObject
{
    [Header("Informações")]
    public int _skill_ID;
    public string _skill_name;
    public SkillClass _skill_class;
    public Sprite _icon;
    public bool _passive;

    [Header("EFEITOS")]
    public SkillEffect _efect;
    public int _valor;

    [Header("Requisitos")]
    public SkillData[] _skill_requisitos;
    public int _custo;
    public bool _aprendido;

    [Header("Descrição/Texto")]
    public string _descricao;
 
}
