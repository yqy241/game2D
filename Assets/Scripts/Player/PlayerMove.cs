using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public int faceDir = 1; // 1表示向右，-1表示向左
    public bool isbacking = false;
    public PlayerAttack playerAttack;
    public Player_Bow bow;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J)&& playerAttack.enabled==true)
        {
            playerAttack.Attack();
        }
        else if(Input.GetKeyDown(KeyCode.K))
        {
            playerAttack.Defense();
        }
    }
    void FixedUpdate()
    {
        if (!isbacking&&!playerAttack.animator.GetBool("isAttacking")&&!playerAttack.animator.GetBool("isDefending") && !bow.Animator.GetBool("isShooting"))
        {
            //获取移动
            float moveX = (Input.GetKey(KeyCode.A) ? -1 : Input.GetKey(KeyCode.D) ? 1 : 0);
            float moveY = (Input.GetKey(KeyCode.S) ? -1 : Input.GetKey(KeyCode.W) ? 1 : 0);
            if (moveX < 0)
            {
                faceDir = -1;
            }
            else if (moveX > 0)
            {
                faceDir = 1;
            }
            transform.localScale = new Vector3(faceDir, 1, 1);
            //传递给动画控制器
            anim.SetFloat("moveX", Mathf.Abs(moveX));
            anim.SetFloat("moveY", Mathf.Abs(moveY));
            //设置速度
            rb.velocity = new Vector2(moveX, moveY) * StatsManager.instance.speed;
        }
        else if(playerAttack.animator.GetBool("isAttacking")||playerAttack.animator.GetBool("isDefending") || bow.Animator.GetBool("isShooting"))
        {
            rb.velocity = Vector2.zero;
        }
    }
    //击退
    public void knockback(Transform enemy,float force,float stuntime)
    {
        isbacking = true;
        Vector2 direction =(transform.position-enemy.position).normalized;
        rb.velocity = direction*force;
        StartCoroutine(KnockbackCounter(stuntime));
    }
    IEnumerator KnockbackCounter(float stuntime)
    {
        yield return new WaitForSeconds(stuntime);
        rb.velocity = Vector2.zero;
        isbacking = false;
    }
}
