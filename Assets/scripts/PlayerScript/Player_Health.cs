using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    
    public TMP_Text healthtest;//玩家生命值显示玩家生命值显示文本
    public Animator textUpdateAnim;//玩家生命值显示动画玩家生命值显示动画
 
    public void Start()
    {
        healthtest.text = "HP:"+StatsManager.instance.currentHealth+"/"+StatsManager.instance.maxHealth;
    }

//玩家生命值变化
    public void HealthChange(int change)
    {
        StatsManager.instance.currentHealth += change;
        textUpdateAnim.Play("HPUpdate");
        healthtest.text = "HP:"+StatsManager.instance.currentHealth+"/"+StatsManager.instance.maxHealth;
        if (StatsManager.instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
