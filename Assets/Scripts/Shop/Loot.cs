using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Loot : MonoBehaviour
{
    public ItemSO item;
    public SpriteRenderer sr;
    public Animator animator;

    public int quantity;
    public static event Action<ItemSO, int> OnLootPickedUp;

    private void OnValidate()
    {
        if(item == null)
        {
            return;
        }
        sr.sprite = item.icon;
        this.name = item.name;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            animator.Play("LootPickup");
            OnLootPickedUp?.Invoke(item, quantity);
            Destroy(gameObject,.5f);
        }
    }
}
