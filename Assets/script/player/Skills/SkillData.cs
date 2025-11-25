using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Nova Skill", menuName = "Skill Tree/Skill Passiva")]
public class SkillData : ScriptableObject
{
    public int _skill_ID;
    public Sprite _icon;
    public string _skill_name;
    public bool _passive;

    public string _descricao;

    public SkillData[] requisitos;

    public int _custo;

    //utilizar um enum para cada skill == skills unicas
    
}
