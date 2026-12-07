using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Animator animator;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public float attackcool = 1f;
    private float attacktime = 0f;
    public float defensecool = 3f;
    private float defensetime = 0f;
    private void Update()
    {
        if (attacktime > 0)
        {
            attacktime -= Time.deltaTime;
        }
        if (defensetime > 0)
        {
            defensetime -= Time.deltaTime;
        }

    }
    public void Attack()
    {
        if (attacktime <= 0)
        {
            animator.SetBool("isAttacking", true);

            attacktime = attackcool;
        }
    }
    public void Defense()
    {
        if (defensetime <= 0&&animator.GetBool("isAttacking")==false)
        {
            animator.SetBool("isDefending", true);

            defensetime = defensecool;
        }
    }
    public void StopDefense()
    {
        animator.SetBool("isDefending", false);
    }
    public void StopAttack()
    {
        animator.SetBool("isAttacking", false);
    }
    public void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.instance.weaponRange, enemyLayer);
        foreach (Collider2D enemy in enemies)
        {
                enemy.GetComponent<Enemy_Hp>().changeHP(-StatsManager.instance.damage);
                enemy.GetComponent<Enemy_knockback>().knockback(transform, StatsManager.instance.knockbackForce, StatsManager.instance.stunTime);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, StatsManager.instance.weaponRange);
    }
}
