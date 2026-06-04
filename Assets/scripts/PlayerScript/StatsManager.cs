using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{

    public static StatsManager instance;


    [Header("Player Health")]
    public int currentHealth=100;//当前生命值
    public int maxHealth=100;//最大生命值

    [Header("Player Combat")]
    public float attackRange = 0.01f;//攻击范围
    public int damage = 10;//伤害值
    public float KonckBackForce;//击退力
    public float stunTime = 0.5f;//眩晕时间
    public float knockBackTime = 0.15f;//击退时间
    public float cooldown = 2f;//攻击冷却时间

    [Header("Player Movement")]
    public float speed = 5f;//移动速度












    public void Awake()
    {
        if(instance == null)
        {
            instance=this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
