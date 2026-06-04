using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    


    public void Start()
    {
        Enemy_StatsManager.instance.currentHealth = Enemy_StatsManager.instance.maxHealth;
    }

    public void HealthChange(int change)
    {
        Enemy_StatsManager.instance.currentHealth += change;
        if (Enemy_StatsManager.instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
        
    }

}
