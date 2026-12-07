using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skillmanager : MonoBehaviour
{
    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointSpent;
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointSpent;
    }
    private void HandleAbilityPointSpent(SkillSlot slot)
    {
        string skillName = slot.skillso.skillName;
        switch (skillName)
        {
            case "MaxHPBoost":
                StatsManager.instance.UpdateMaxHP(1);
                break;
            case "DamageBoost":
                StatsManager.instance.UpdateDamage(1);
                break;
            case "SpeedBoost":
                StatsManager.instance.UpdateSpeed(1);
                break;
        }
    }
}
