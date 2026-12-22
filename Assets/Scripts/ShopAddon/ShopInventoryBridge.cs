using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 桥接层：不改现有 InventoryManager / InventorySlot / ItemSO 的源码，
/// 只通过它们已有的 public 字段和方法完成金币与物品的读写。
/// 由 ShopSession 自动挂载，无需在场景中手动添加。
/// </summary>
public class ShopInventoryBridge : MonoBehaviour
{
    [Tooltip("每格最大堆叠数（对应教程 Part V 的 stackSize；因不改 ItemSO，统一在此配置）")]
    public int maxStackPerSlot = 3;

    private InventoryManager inventory;

    public InventoryManager Inventory
    {
        get
        {
            if (inventory == null) inventory = FindFirstObjectByType<InventoryManager>();
            return inventory;
        }
    }

    public int Gold
    {
        get { return Inventory != null ? Inventory.gold : 0; }
    }

    public InventorySlot[] GetSlots()
    {
        if (Inventory == null || Inventory.ItemSlots == null) return new InventorySlot[0];
        return Inventory.ItemSlots;
    }

    public void RefreshGoldText()
    {
        if (Inventory != null && Inventory.goldText != null)
            Inventory.goldText.text = Inventory.gold.ToString();
    }

    public void AddGold(int amount)
    {
        if (Inventory == null) return;
        Inventory.gold += amount;
        RefreshGoldText();
    }

    public bool SpendGold(int amount)
    {
        if (Inventory == null || Inventory.gold < amount) return false;
        Inventory.gold -= amount;
        RefreshGoldText();
        return true;
    }

    /// <summary>带堆叠上限的加物品，返回实际放入的数量</summary>
    public int AddItem(ItemSO item, int amount)
    {
        if (item == null || amount <= 0 || Inventory == null) return 0;

        // 金币类物品走现有的金币逻辑（isGoid 是项目原有字段）
        if (item.isGoid)
        {
            AddGold(amount);
            return amount;
        }

        InventorySlot[] slots = GetSlots();
        int left = amount;

        // 先填已有同类格子
        foreach (InventorySlot slot in slots)
        {
            if (left <= 0) break;
            if (slot == null || slot.item != item) continue;
            int room = maxStackPerSlot - slot.quantity;
            if (room <= 0) continue;
            int add = Mathf.Min(room, left);
            slot.quantity += add;
            left -= add;
            slot.UpdateUI();
        }

        // 再填空格
        foreach (InventorySlot slot in slots)
        {
            if (left <= 0) break;
            if (slot == null || slot.item != null) continue;
            int add = Mathf.Min(maxStackPerSlot, left);
            slot.item = item;
            slot.quantity = add;
            left -= add;
            slot.UpdateUI();
        }

        return amount - left;
    }

    /// <summary>背包是否还放得下指定数量</summary>
    public bool HasRoom(ItemSO item, int amount)
    {
        if (item == null || Inventory == null) return false;
        if (item.isGoid) return true;

        int room = 0;
        foreach (InventorySlot slot in GetSlots())
        {
            if (slot == null) continue;
            if (slot.item == item) room += maxStackPerSlot - slot.quantity;
            else if (slot.item == null) room += maxStackPerSlot;
        }
        return room >= amount;
    }

    /// <summary>移除指定数量，返回实际移除数量</summary>
    public int RemoveItem(ItemSO item, int amount)
    {
        if (item == null || Inventory == null || amount <= 0) return 0;

        int left = amount;
        foreach (InventorySlot slot in GetSlots())
        {
            if (left <= 0) break;
            if (slot == null || slot.item != item) continue;
            int take = Mathf.Min(slot.quantity, left);
            slot.quantity -= take;
            left -= take;
            if (slot.quantity <= 0)
            {
                slot.item = null;
                slot.quantity = 0;
            }
            slot.UpdateUI();
        }
        return amount - left;
    }

    public int CountItem(ItemSO item)
    {
        int total = 0;
        foreach (InventorySlot slot in GetSlots())
        {
            if (slot != null && slot.item == item) total += slot.quantity;
        }
        return total;
    }

    /// <summary>背包中的物品种类（用于 Sell 列表）</summary>
    public List<ItemSO> DistinctItems()
    {
        List<ItemSO> result = new List<ItemSO>();
        foreach (InventorySlot slot in GetSlots())
        {
            if (slot != null && slot.item != null && !slot.item.isGoid && !result.Contains(slot.item))
                result.Add(slot.item);
        }
        return result;
    }
}
