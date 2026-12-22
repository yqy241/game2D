using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 交易中枢（对应教程 "Buying and Selling" 一集）。
/// 挂到场景任意 GameObject 上，配置 goods 列表即可；
/// 会自动挂载桥接层并生成商店面板，不需要额外拖拽。
/// </summary>
public class ShopSession : MonoBehaviour
{
    public static ShopSession instance;

    [Tooltip("商店出售的商品：拖入 ItemSO 资产并填写买卖价格")]
    public List<ShopEntry> goods = new List<ShopEntry>();

    [Tooltip("不在 goods 列表里的物品，出售时使用的默认价格")]
    public int defaultSellPrice = 5;

    private ShopInventoryBridge bridge;
    private ShopWindow window;

    public event Action OnChanged;

    public ShopInventoryBridge Bridge { get { return bridge; } }

    private void Awake()
    {
        instance = this;

        bridge = FindFirstObjectByType<ShopInventoryBridge>();
        if (bridge == null) bridge = gameObject.AddComponent<ShopInventoryBridge>();

        window = FindFirstObjectByType<ShopWindow>();
        if (window == null)
            window = new GameObject("ShopWindow").AddComponent<ShopWindow>();
        window.Setup(this, bridge);
        Debug.Log("[Shop] Session ready: goods=" + goods.Count
                  + ", gold=" + bridge.Gold + ", slots=" + bridge.GetSlots().Length);
    }

    public bool IsOpen { get { return window != null && window.IsOpen; } }
    public void Open() { if (window != null) window.Open(); }
    public void Close() { if (window != null) window.Close(); }
    public void Toggle() { if (window != null) window.Toggle(); }

    public ShopEntry FindEntry(ItemSO item)
    {
        foreach (ShopEntry entry in goods)
        {
            if (entry != null && entry.item == item) return entry;
        }
        return null;
    }

    public int SellPriceOf(ItemSO item)
    {
        ShopEntry entry = FindEntry(item);
        return entry != null ? entry.sellPrice : defaultSellPrice;
    }

    /// <summary>购买一件商品：先校验金币与背包空间，再一次性完成交易</summary>
    public bool Buy(int index)
    {
        if (index < 0 || index >= goods.Count) return false;
        ShopEntry entry = goods[index];
        if (entry == null || entry.item == null) return false;

        if (entry.stock == 0)
        {
            Debug.Log("[Shop] Sold out");
            return false;
        }
        if (bridge.Gold < entry.buyPrice)
        {
            Debug.Log("[Shop] Not enough gold. Need " + entry.buyPrice);
            return false;
        }
        if (!bridge.HasRoom(entry.item, 1))
        {
            Debug.Log("[Shop] Inventory is full");
            return false;
        }

        if (!bridge.SpendGold(entry.buyPrice)) return false;
        bridge.AddItem(entry.item, 1);
        if (entry.stock > 0) entry.stock--;

        Debug.Log("[Shop] Bought " + entry.item.itemName + " for " + entry.buyPrice);
        Notify();
        return true;
    }

    /// <summary>出售一件背包物品</summary>
    public bool Sell(ItemSO item)
    {
        if (item == null || item.isGoid) return false;

        int price = SellPriceOf(item);
        if (bridge.RemoveItem(item, 1) < 1) return false;
        bridge.AddGold(price);

        // 卖给商店的东西回到货架上（有限库存时）
        ShopEntry entry = FindEntry(item);
        if (entry != null && entry.stock >= 0) entry.stock++;

        Debug.Log("[Shop] Sold " + item.itemName + " for " + price);
        Notify();
        return true;
    }

    public void Notify()
    {
        OnChanged?.Invoke();
    }
}
