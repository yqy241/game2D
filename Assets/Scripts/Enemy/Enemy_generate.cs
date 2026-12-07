using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_generate : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform generate_transform;
    void Start()
    {
        //游戏开始时立即生成一个敌人
        SpawnEnemy();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 取消当前选中的 UI，防止空格同时触发按钮点击
            if (UnityEngine.EventSystems.EventSystem.current != null)
            {
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            }
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        // 核心生成方法
        Instantiate(enemyPrefab, generate_transform.position, generate_transform.rotation);
    }

}
