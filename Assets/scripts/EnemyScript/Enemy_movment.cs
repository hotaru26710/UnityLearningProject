using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_movment : MonoBehaviour
{

    private Rigidbody2D rb;
    
    
    public Animator anim;
    
    public Transform DetectionPoint;
    
    public LayerMask PlayerLayer;
   

    private float YOffset = 0.5f; //敌人检测点的Y轴偏移量
    private EnemyState currentState;    
    private float attackCooldownTimer;
    private Vector2 TargetPosition;
    private int FacingDirection = 1; //1表示右，-1表示左
    private Transform player;
    private Transform PlayerTargetPoint;
    
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        changeState(EnemyState.Idle);

    }

    // Update is called once per frame
    void Update()
    {
        if(currentState!=EnemyState.KnockBacked){
            CheckForPlayer();
            if(attackCooldownTimer > 0)
            {
                attackCooldownTimer -= Time.deltaTime;
            }
            if(currentState==EnemyState.Chasing){
                Chase();
            }
            else if(currentState==EnemyState.Attacking){
                rb.velocity = Vector2.zero;
            }
        }
        
    }

    public void Chase()
    {
        
        Vector2 direction = (TargetPosition - (Vector2)transform.position).normalized;
        rb.velocity = direction * Enemy_StatsManager.instance.speed;
        if(direction.x > 0 && transform.localScale.x < 0||
        direction.x < 0 && transform.localScale.x > 0)
        {
        Flip();
        }
    }

    
    private void CheckForPlayer()
    {
        
        Collider2D[] hitPlayer = Physics2D.OverlapCircleAll(DetectionPoint.position, Enemy_StatsManager.instance.PlayerDetectRange, PlayerLayer);
        if(hitPlayer.Length > 0)
        {
            Vector2 playerPosition = hitPlayer[0].transform.position;
            TargetPosition = playerPosition+Vector2.up*YOffset;
            if(Vector2.Distance(transform.position, TargetPosition) <= Enemy_StatsManager.instance.attackRange && attackCooldownTimer <= 0)
            {
            attackCooldownTimer = Enemy_StatsManager.instance.attackCooldown;
            changeState(EnemyState.Attacking);
            }
            else if(Vector2.Distance(transform.position, TargetPosition) > Enemy_StatsManager.instance.attackRange && currentState != EnemyState.Attacking)
            {
                changeState(EnemyState.Chasing);
            }
            
        }
        else
        {
            rb.velocity = Vector2.zero;
            changeState(EnemyState.Idle);
        }
        
    }
    
     

    void Flip()
    {
        FacingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    public void changeState(EnemyState newState)
    {
        //退出当前状态
        if (currentState == EnemyState.Idle)
        {
            anim.SetBool("isIdle", false);
        }
        else if (currentState == EnemyState.Chasing)
        {
            anim.SetBool("isChasing", false);
        }
        else if (currentState == EnemyState.Attacking)
        {
            anim.SetBool("isAttacking", false);
        }
        
        //更改状态
        currentState = newState;

        //进入新状态
        if (currentState == EnemyState.Idle)
        {
            anim.SetBool("isIdle", true);
        }
        else if (currentState == EnemyState.Chasing)
        {
            anim.SetBool("isChasing", true);
        }
        else if (currentState == EnemyState.Attacking)
        {
            anim.SetBool("isAttacking", true);
        }
    }
    
}


public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    KnockBacked
}