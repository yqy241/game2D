using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Bow : MonoBehaviour
{
    public Transform Arrow_LaunchPoint;
    public GameObject Arrow;
    public Animator Animator;
    private Vector2 directon=Vector2.right;
    public float shootcool= 0.5f;
    private float shoottimer = 0f;
    public int faceDir = 1; // 1表示向右，-1表示向左

    void Update()
    {
        shoottimer -= Time.deltaTime;
        HandleAiming();
        if (Input.GetKeyDown(KeyCode.J) && shoottimer <= 0f)
        {
            Animator.SetBool("isShooting", true); 
        }
    }
    private void OnEnable()
    {
        Animator.SetLayerWeight(0, 0);
        Animator.SetLayerWeight(1, 1);
    }
    private void OnDisable()
    {
        Animator.SetLayerWeight(0, 1);
        Animator.SetLayerWeight(1, 0);
    }

    private void HandleAiming()
    {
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
        directon = new Vector2(moveX, moveY).normalized;
        if(directon == Vector2.zero)
        {
            directon = Vector2.right * faceDir;
        }
        Animator.SetFloat("aimx", directon.x);
        Animator.SetFloat("aimy", directon.y);
    }
    public void Shoot()
    {
        if (shoottimer <= 0f)
        {
            Arrow arrow = Instantiate(Arrow, Arrow_LaunchPoint.position, Quaternion.identity).GetComponent<Arrow>();
            arrow.direction = directon;
            shoottimer = shootcool;
        }
    }
    public void StopShooting()
    {
        Animator.SetBool("isShooting", false);
    }
}
