using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    public static StatsManager instance;

    public TMP_Text healthText;
    //玩家攻击属性
    public int damage=1;
    public int arrowdamage = 1;
    public float weaponRange=0.8f;
    public float knockbackForce=20f;
    public float arrowknockbackForce = 5f;
    public float stunTime=0.2f;
    //移动属性
    public float speed=5f;
    //健康属性
    public int maxHealth=20;
    public int currentHealth=20;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateMaxHP(int amount)
    {
        maxHealth += amount;
        healthText.text = "HP:" + currentHealth + "/" + maxHealth;
    }

    public void UpdateDamage(int amount)
    {
        damage += amount;
    }
    public void UpdateSpeed(int amount)
    {
        speed += amount;
    }

}
