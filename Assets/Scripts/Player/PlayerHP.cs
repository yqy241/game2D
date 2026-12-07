using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    public TMP_Text hpText;
    public Animator hpanim;
    private void Start()
    {
        hpText.text = "HP:"+StatsManager.instance.currentHealth+ "/" + StatsManager.instance.maxHealth; 
    }
    public void changeHP(int amount)
    {
        StatsManager.instance.currentHealth += amount;
        hpanim.Play("TextUpdata");
        hpText.text = "HP:" + StatsManager.instance.currentHealth + "/" + StatsManager.instance.maxHealth;
        if (StatsManager.instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
