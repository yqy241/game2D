using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SkillTreeManager : MonoBehaviour
{
    public SkillSlot[] skillslots;
    public TMP_Text pointstext;
    public int availablepoints;

    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointsSpent;
        SkillSlot.OnSkillMaxed += HandleSkillMaxed;
        Expmanager.OnlevelUp += UpdataAbilityPoints;
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointsSpent;
        SkillSlot.OnSkillMaxed -= HandleSkillMaxed;
        Expmanager.OnlevelUp -= UpdataAbilityPoints;
    }
    private void Start()
    {
        foreach (SkillSlot slot in skillslots)
        {
            SkillSlot currentSlot = slot;  
            currentSlot.skillbutton.onClick.AddListener(() => CheckAvailablePoints(currentSlot));
        }
        UpdataAbilityPoints(0);
    }
    private void CheckAvailablePoints(SkillSlot slot)
    {
        if (availablepoints > 0)
        {
            slot.TryUpgradeSkill();
        }
        // 点击后立即取消选中，避免后续空格误触
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void HandleAbilityPointsSpent(SkillSlot slot)
    {
        if (availablepoints > 0)
        {
            UpdataAbilityPoints(-1);
        }
    }

    private void HandleSkillMaxed(SkillSlot skillslot)
    {
        foreach (SkillSlot slot in skillslots)
        {
            if (!slot.isUnlocked && slot.CanUnlockSkill())
            {
                slot.Unlock();
            }
        }
    }
    public void UpdataAbilityPoints(int amount)
    {
        availablepoints += amount;
        pointstext.text = "Points:" + availablepoints;
    }
}
