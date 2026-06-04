using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Transform attackPoint;//攻击点位置
    public LayerMask enemyLayers;//敌人层

    public Animator anim;
    private float Timer;

    public void Update()
    {
//攻击冷却时间
        if(Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
    }
    public void Slash()
    {
//攻击
        if(Timer <= 0)
        {
            anim.SetBool("isAttacking", true);
            transform.GetComponent<PlayerMovement>().Attacking();
            Timer = StatsManager.instance.cooldown;
        }
    }

//攻击伤害
    private void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.instance.attackRange, enemyLayers);
            if(enemies.Length > 0)
            {
                enemies[0].GetComponent<Enemy_Health>().HealthChange(-StatsManager.instance.damage);
                enemies[0].GetComponent<Enemy_KnockBack>().KnockBack(transform, StatsManager.instance.KonckBackForce, StatsManager.instance.knockBackTime, StatsManager.instance.stunTime);
            }
    }

//攻击结束
    public void FinishAttack()
    {
        anim.SetBool("isAttacking", false);
        transform.GetComponent<PlayerMovement>().FinishAttacking();
    }

//绘制攻击范围
    private void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, StatsManager.instance.attackRange);
    }
}
