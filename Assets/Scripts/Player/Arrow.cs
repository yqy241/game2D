using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 direction= Vector2.right;
    public float lifetime = 5f;
    public float speed = 10f;
    public LayerMask enemyLayer;
    public LayerMask nearbyLayer;
    public SpriteRenderer sr;
    public Sprite buriedSprite;
    void Start()
    {
        rb.velocity = direction * speed;
        RotateArrow();
        Destroy(gameObject, lifetime);
    }
    private void RotateArrow()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if ((enemyLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            collision.gameObject.GetComponent<Enemy_Hp>().changeHP(-StatsManager.instance.arrowdamage);
            collision.gameObject.GetComponent<Enemy_knockback>().knockback(transform, StatsManager.instance.arrowknockbackForce, StatsManager.instance.stunTime);
            AttachToTarget(collision.gameObject.transform);
            this.GetComponent<BoxCollider2D>().enabled = false;
        }
        else if((nearbyLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            AttachToTarget(collision.gameObject.transform);
            this.GetComponent<BoxCollider2D>().enabled = false;
        }
    }
    private void AttachToTarget(Transform target)
    {
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        transform.SetParent(target);
        sr.sprite = buriedSprite;
        Destroy(this, 5f);
    }
}
