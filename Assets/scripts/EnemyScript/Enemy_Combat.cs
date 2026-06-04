using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    public Transform AttackPoint;
    public LayerMask PlayerLayer;

    

    public void Attack()
    {
        //攻击逻辑
        Collider2D[] hitPlayer = Physics2D.OverlapCircleAll(AttackPoint.position, Enemy_StatsManager.instance.AttackRange, PlayerLayer);
        if(hitPlayer.Length > 0)
        {
            hitPlayer[0].GetComponent<PlayerHealth>().HealthChange(-Enemy_StatsManager.instance.damage);
            hitPlayer[0].GetComponent<PlayerMovement>().KnockBack(transform, Enemy_StatsManager.instance.KonckBackForce, Enemy_StatsManager.instance.stunTime);

        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackPoint.position, Enemy_StatsManager.instance.AttackRange);
    }

    
}
