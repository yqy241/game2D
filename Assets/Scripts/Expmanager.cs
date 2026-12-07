using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Expmanager : MonoBehaviour
{
    public int level;
    public int currentExp;
    public int expToNextLevel=10;
    public float expMultiplier = 1.2f;
    public Slider expslider;
    public TMP_Text expText;
    public TMP_Text hpText;
    public static event Action<int> OnlevelUp;
    private void Start()
    {
        UpdateExpUI();
    }
    private void OnEnable()
    {
        Enemy_Hp.EnemyDeathEvent += GainExp;
    }

    private void OnDisable()
    {
        Enemy_Hp.EnemyDeathEvent -= GainExp;
    }
    public void GainExp(int exp)
    {
        currentExp += exp;
        if (currentExp >= expToNextLevel)
        {
            levelup();
        }
        UpdateExpUI();
    }
    private void levelup()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * expMultiplier);
        StatsManager.instance.currentHealth = StatsManager.instance.maxHealth;
        hpText.text = "HP:" + StatsManager.instance.currentHealth + "/" + StatsManager.instance.maxHealth;
        OnlevelUp?.Invoke(level);
    }
    public void UpdateExpUI()
    {
        expslider.maxValue = expToNextLevel;
        expslider.value = currentExp;
        expText.text = "Level: " + level;
    }
}
