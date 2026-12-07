using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Hp : MonoBehaviour
{
    public int maxHp = 10;
    public int currentHp = 10;
    public int expValue = 3;
    public delegate void OnEnemyDeath(int expValue);
    public static event OnEnemyDeath EnemyDeathEvent;
    void Start()
    {
        currentHp = maxHp;
    }
    public void changeHP(int amount)
    {
        currentHp += amount;
        if (currentHp <= 0)
        {
            EnemyDeathEvent(expValue);
            Destroy(gameObject);
        }
    }
}
