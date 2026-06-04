using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_StatsManager : MonoBehaviour
{
    public static Enemy_StatsManager instance;

    [Header("EnemyCombat")]
    public int damage = 1;
    public float KonckBackForce;
    public float stunTime = 0.2f;
    public float AttackRange = 0.5f;

    [Header("EnemyHealth")]
    public int currentHealth;
    public int maxHealth;
    
    [Header("EnemyMovement")]
    public float PlayerDetectRange;
    public float attackCooldown = 2f;
    public float speed;
    public float attackRange;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
