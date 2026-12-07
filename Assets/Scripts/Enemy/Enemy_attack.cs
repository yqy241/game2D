using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_attack : MonoBehaviour
{
    public int damage = 1;
    public Transform attackpoint;
    public float attackRange = 0.5f;
    public float backforce = 20f;
    public float stuntime=0.5f;
    public LayerMask playerLayer;


    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackpoint.position, attackRange, playerLayer);
        if (hits.Length > 0)
        {
            if (hits[0].GetComponent<Animator>().GetBool("isDefending")==false) {
                hits[0].GetComponent<PlayerHP>().changeHP(-damage);
                hits[0].GetComponent<PlayerMove>().knockback(transform, backforce, stuntime);
            }
        }
    }
}
