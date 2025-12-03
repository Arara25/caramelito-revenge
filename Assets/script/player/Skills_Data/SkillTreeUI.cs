using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeUI : MonoBehaviour
{
    public SkillData skillData;
    public SkillManager skillManager;
    public Image iconImage;          

    void Start()
    {
        if (skillData != null && iconImage != null)
        {
            iconImage.sprite = skillData._icon;
        }
    }

    public void OnClickSkill()
    {
        skillManager.ComprarSkill(skillData);
    }
}
