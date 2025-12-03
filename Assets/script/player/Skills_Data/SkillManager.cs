using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public playerAtributos PlayerAtributos;

    public List<SkillData> skillsAprendidas = new List<SkillData>();

    // verifica se consegue comprar a skill e retorna true ou false
    public bool LiberarSkill(SkillData skill)
    {
        if (skillsAprendidas.Contains(skill)) // verifica se já está aprendida
        {
            return false;
        }

        if (PlayerAtributos._skillpoints < skill._custo) // verifica o custo da skill
        {
            return false;
        }

        foreach (var requisito in skill._skill_requisitos) // verifica se tem algum requisito pendente
        {
            if (!skillsAprendidas.Contains(requisito))
                return false;
        }

        return true;
    }

    // tenta comprar a skill e se comprar aplica a skill passiva apenas
    public void ComprarSkill(SkillData skill)
    {
        if (!LiberarSkill(skill))
        {
            Debug.Log("Não pode comprar " + skill._skill_name);
            return;
        }

        PlayerAtributos._skillpoints -= skill._custo;
        skillsAprendidas.Add(skill);

        AplicarPassiva(skill);

    }

    // aplica os efeitos passivos
    public void AplicarPassiva(SkillData skill)
    {
        switch (skill._efect)
        {
            case SkillEffect._Aumentar_Vida:
                PlayerAtributos._hp += skill._valor;
                break;
        }
    }
}
