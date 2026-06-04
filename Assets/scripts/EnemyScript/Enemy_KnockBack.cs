using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_KnockBack : MonoBehaviour
{
    private float YOffset = 0.5f; //敌人检测点的Y轴偏移量

    private Rigidbody2D rb;
    private Enemy_movment enemy_Movment;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy_Movment = GetComponent<Enemy_movment>();
    }

    public void KnockBack(Transform enemy,float KnockBackForce,float knockBackTime,float stunTime)
    {
        enemy_Movment.changeState(EnemyState.KnockBacked);
        Vector2 direction = (transform.position - enemy.position + Vector3.up * YOffset).normalized;
        rb.velocity = direction * KnockBackForce;
        Debug.Log("KnockBack");
        StartCoroutine(stunTimer(knockBackTime,stunTime));
        
    }

    IEnumerator stunTimer(float knockBackTime,float stunTime)
    {
        yield return new WaitForSeconds(knockBackTime);
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime);
        enemy_Movment.changeState(EnemyState.Idle);
    }


}
