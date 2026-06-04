using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public GameObject[] StatsSlots;
    public CanvasGroup statsCanvas;

    private bool StatsOpen = false;

    public void Start()
    {
        UpdateAllStats();
    }
    public void Update()
    {
//切换统计界面
        if (Input.GetButtonDown("ToggleStats"))
        {
            if(StatsOpen)
            {
                statsCanvas.alpha = 0;
                StatsOpen = false;
            }
            else
            {
                statsCanvas.alpha = 1;
                StatsOpen = true;
            }
        }
    }

//更新UI显示
    public void UpdateDamage()
    {
        StatsSlots[0].GetComponentInChildren<TMP_Text>().text = "Damage: " + StatsManager.instance.damage;
    }
    public void UpdateSpeed()
    {
        StatsSlots[1].GetComponentInChildren<TMP_Text>().text = "Speed: " + StatsManager.instance.speed;
    }

//更新所有UI显示
    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
    }


}
