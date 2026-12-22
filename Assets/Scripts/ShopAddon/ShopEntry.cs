using System;
using UnityEngine;

/// <summary>商店里的一件商品。价格放在这里，不需要改动现有的 ItemSO 资产。</summary>
[Serializable]
public class ShopEntry
{
    public ItemSO item;

    [Tooltip("玩家买入价")]
    public int buyPrice = 10;

    [Tooltip("玩家卖出价")]
    public int sellPrice = 5;

    [Tooltip("库存数量，-1 表示无限")]
    public int stock = -1;
}
