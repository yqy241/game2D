using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_knockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private Enemy_move enemyMove;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMove = GetComponent<Enemy_move>();
    }
    public void knockback(Transform player, float force, float stuntime)
    {
        enemyMove.ChangeState(EnemyState.Knockback);
        StartCoroutine(KnockbackCounter(stuntime));
        Vector2 direction = (transform.position - player.position).normalized;
        rb.velocity = direction * force;
    }
    IEnumerator KnockbackCounter(float stuntime)
    {
        yield return new WaitForSeconds(stuntime);
        enemyMove.ChangeState(EnemyState.Idle);
    }
}
