using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Change : MonoBehaviour
{
    public PlayerAttack attack;
    public Player_Bow bow;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            attack.enabled = !attack.enabled;
            bow.enabled = !bow.enabled;
        }
    }
}
