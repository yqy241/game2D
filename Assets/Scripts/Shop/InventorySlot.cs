using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour,IPointerClickHandler
{
    public ItemSO item;
    public int quantity;
    public Image ItemImage;
    public TMP_Text quantityText;

    private InventoryManager inventoryManager;
    private void Start()
    {
        inventoryManager = GetComponent<InventoryManager>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(quantity > 0)
        {
            if(eventData.button == PointerEventData.InputButton.Left)
            {
                inventoryManager.UseItem(this);
            }   
        }
    }

    public void UpdateUI()
    {
        if (item != null)
        {
            ItemImage.sprite = item.icon;
            ItemImage.gameObject.SetActive(true);
            quantityText.text = quantity.ToString();
        }
        else
        {
            ItemImage.gameObject.SetActive(false);
            quantityText.text = "";
        }
    }
}
