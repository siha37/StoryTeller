using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicTextManager : MonoBehaviour
{
    private bool First = true;
    private bool Two = true;
    private FightTextOutPut textOutPut;
    public GameObject ENEMY;
    private PlayerInfo Playerinfo;
    private float StartHP;

    private void Start()
    {
        textOutPut = this.transform.GetChild(0).GetComponent<FightTextOutPut>();
           Playerinfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInfo>();
        StartHP = Playerinfo.PlayerHp;
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && First)
        {
            StartCoroutine(textOutPut.ShowText(1,0));
            First = false;
        }
    }
    private void Update()
    {
        if (ENEMY.transform.childCount == 0 && Two)
        {
            Two = false;
            if (Playerinfo.PlayerHp == StartHP)
            {
                StartCoroutine(textOutPut.ShowText(2,1));
            }
            else
            {
                StartCoroutine(textOutPut.ShowText(3,4,2));
            }
        }
    }
}
