using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    public GameObject[] statsSlots;
    public CanvasGroup canvasGroup;
    private bool statsopen = false;
    private void Start()
    {
        UpdataAll();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (statsopen)
            {
                Time.timeScale = 1;
                canvasGroup.alpha = 0;
                statsopen = false;
            }
            else
            {
                Time.timeScale = 0;
                canvasGroup.alpha = 1;
                statsopen = true;
            }
        }
    }
    public void UpdataDamege()
    {
        statsSlots[0].GetComponentInChildren<TMP_Text>().text = "Damage: " + StatsManager.instance.damage;
    }
    public void UpdataSpeed()
    {
        statsSlots[1].GetComponentInChildren<TMP_Text>().text = "Speed: " + StatsManager.instance.speed;
    }
    public void UpdataAll()
    {
        UpdataDamege();
        UpdataSpeed();
    }
}
