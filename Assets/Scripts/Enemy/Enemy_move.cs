using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_move : MonoBehaviour
{
    //为了移动，要与刚体组件绑定
    private Rigidbody2D rb;
    private Transform target;
    public float speed = 1;
    public float PlayerCheckRange = 5;
    public Transform CheckPoint;
    public LayerMask playerLayer;
    public float attackCooldown = 1f; // 攻击冷却时间
    private float attackTimer = 0f; // 攻击计时器
    private bool isMoving = false;
    public Animator animator;
    private EnemyState enemystate;
    private float attackRange = 1.5f; // 攻击范围
    // Start is called before the first frame update
    void Start()
    {
        //在开始时与自身的刚体组件绑定
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
        ChangeState(EnemyState.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        if (enemystate != EnemyState.Knockback)
        {
            CheckPlayer();
            if (attackTimer > 0)
            {
                attackTimer -= Time.deltaTime;
            }
            if (enemystate == EnemyState.Chasing)
            {
                chase();
            }
            else if (enemystate == EnemyState.Attacking)
            {
                rb.velocity = Vector3.zero;
            }
        }
    }
    private void chase()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        
            if (direction.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        
        rb.velocity = direction * speed;
    }
    private void CheckPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(CheckPoint.position,PlayerCheckRange,playerLayer);
        if (hits.Length > 0)
        {
            target = hits[0].transform;
            if (Vector2.Distance(transform.position, target.transform.position) <= attackRange && attackTimer <= 0)
            {
                ChangeState(EnemyState.Attacking);
                attackTimer = attackCooldown;
            }
            else if(Vector2.Distance(transform.position, target.position) > attackRange&&enemystate!=EnemyState.Attacking)
            {
                ChangeState(EnemyState.Chasing);
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }

    }

    public void ChangeState(EnemyState newstate)
    {
        //退出旧动画
        if (enemystate == EnemyState.Idle) animator.SetBool("isIdle", false);
        else if (enemystate == EnemyState.Chasing) animator.SetBool("isChasing", false);
        else if (enemystate == EnemyState.Attacking) animator.SetBool("isAttacking", false);

        enemystate = newstate;
        if (enemystate == EnemyState.Idle) animator.SetBool("isIdle", true);
        else if (enemystate == EnemyState.Chasing) animator.SetBool("isChasing", true);
        else if (enemystate == EnemyState.Attacking) animator.SetBool("isAttacking", true);
    }
    //可视化视野范围
    private void OnDrawGizmosSelected() { 
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(CheckPoint.position, PlayerCheckRange);
    }
}
public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    Knockback
}