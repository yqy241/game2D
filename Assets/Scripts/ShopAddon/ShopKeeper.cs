using UnityEngine;

/// <summary>
/// 世界中的商人（对应教程 "get shop keepers into the world" 一集）。
/// 挂在带 2D Trigger 碰撞体的商人 GameObject 上，玩家靠近按 E 开关商店。
/// </summary>
public class ShopKeeper : MonoBehaviour
{
    [Tooltip("交互按键")]
    public KeyCode interactKey = KeyCode.E;

    [Tooltip("可选的「按 E」提示物体，留空则不显示")]
    public GameObject hint;

    private bool playerInRange = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("[Shop] Player entered merchant range");
            if (hint != null) hint.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (hint != null) hint.SetActive(false);
            if (ShopSession.instance != null && ShopSession.instance.IsOpen)
                ShopSession.instance.Close();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            Debug.Log("[Shop] E pressed | inRange=" + playerInRange
                      + " | session=" + (ShopSession.instance != null));
        }
        if (playerInRange && Input.GetKeyDown(interactKey) && ShopSession.instance != null)
        {
            ShopSession.instance.Toggle();
        }
    }
}
