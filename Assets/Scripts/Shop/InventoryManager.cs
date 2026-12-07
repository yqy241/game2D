using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public int gold;
    public InventorySlot[] ItemSlots;
    public TMP_Text goldText;
    private void OnEnable()
    {
        Loot.OnLootPickedUp += AddItem;
    }
    private void OnDisable()
    {
        Loot.OnLootPickedUp -= AddItem;
    }
    private void Start()
    {
        foreach (var slot in ItemSlots)
        {
            slot.UpdateUI();
        }
    }
    public void AddItem(ItemSO item, int quantity)
    {
        if (item.isGoid)
        {
            gold += quantity;
            goldText.text =gold.ToString();
            return;
        }
        else
        {
            foreach (var slot in ItemSlots)
            {
                if (slot.item == null)
                {
                    slot.item = item;
                    slot.quantity = quantity;
                    slot.UpdateUI();
                    return;
                }
            }
        }
    }

    public void UseItem(InventorySlot slot)
    {
        if (slot.item!=null&&slot.quantity > 0)
        {
            Debug.Log("Using"+slot.item.name);
        }
    }
}
