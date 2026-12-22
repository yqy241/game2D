using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 鼠标悬停时显示物品信息（对应教程最后一集：hover 时展示物品属性面板）。
/// 由 ShopWindow 自动挂到每一行上。
/// </summary>
public class ShopHoverInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string title;
    [TextArea] public string body;
    public ShopWindow window;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (window != null) window.ShowInfo(title, body);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (window != null) window.ClearInfo();
    }
}
