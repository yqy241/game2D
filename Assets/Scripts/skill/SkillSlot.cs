using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlot : MonoBehaviour
{
    public Skillso skillso;
    public Image skillIcon;
    public int currentLevel;
    public bool isUnlocked;
    public TMP_Text skilllevelText;
    public Button skillbutton;
    public List<SkillSlot> prerequisiteSkillSlots;

    public static event Action <SkillSlot> OnAbilityPointSpent;
    public static event Action<SkillSlot> OnSkillMaxed;
    private void OnValidate()
    {
        if(skillso != null&&skilllevelText!=null)
        {
            UpdataUI();
        }
    }

    public void TryUpgradeSkill()
    {
        if (isUnlocked && currentLevel < skillso.maxlevel)
        {
            currentLevel++;
            OnAbilityPointSpent?.Invoke(this);
            if (currentLevel >= skillso.maxlevel)
            {
                OnSkillMaxed?.Invoke(this);
            }
            UpdataUI();
        }
    }

    public bool CanUnlockSkill()
    {
        foreach (SkillSlot slot in prerequisiteSkillSlots)
        {
            if (!slot.isUnlocked||slot.currentLevel<slot.skillso.maxlevel)
            {
                return false;
            }
        }
        return true;
    }

    public void Unlock()
    {
        isUnlocked = true;
        UpdataUI();
    }

    private void UpdataUI()
    {
        skillIcon.sprite = skillso.skillIcon;
        if (isUnlocked)
        {
            skillbutton.interactable = true;
            skilllevelText.text=currentLevel.ToString()+"/"+skillso.maxlevel.ToString();
            skillIcon.color = Color.white;
        }
        else
        {
            skillbutton.interactable=false;
            skilllevelText.text = "Locked";
            skillIcon.color = Color.grey;
        }
    }
}
