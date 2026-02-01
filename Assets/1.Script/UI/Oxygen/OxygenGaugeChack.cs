using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OxygenGaugeChack : MonoBehaviour
{
    GameObject FrontGauge;
    PlayerInfo Playerinfo;
    public float DownTime = 2;
    public float Damage =2;
    private int Count =9;
    public bool DisalbeOxygen = true;
    private bool Dilling = false;
    //2,3
    private void Start()
    {
        FrontGauge = this.transform.GetChild(1).gameObject;
        Playerinfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInfo>();
        for (int i = 0; i < this.transform.childCount; i++)
        {
            this.transform.GetChild(i).gameObject.SetActive(false);
        }
    }
    private void Update()
    {
        if (!DisalbeOxygen && !Dilling)
        {
            for (int i = 0; i < this.transform.childCount; i++)
            {
                if(!this.transform.GetChild(i).gameObject.activeSelf) 
                {
                    this.transform.GetChild(i).gameObject.SetActive(true);
                }
            }
            Dilling = true;
            StartCoroutine(Dill());
        }
    }
    IEnumerator Dill()
    {
        Playerinfo.NoKnockBackDamage(Damage);
        yield return new WaitForSeconds(DownTime);
        Dilling = false;
    }
    public void OxygenDownStart()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            this.transform.GetChild(i).gameObject.SetActive(true);
        }
        StopAllCoroutines();
        StartCoroutine(DownCount());
    }
    IEnumerator DownCount()
    {
        for(int i=Count;i >= 0;i--)
        {
            Count = i;
            yield return new WaitForSeconds(DownTime);
            FrontGauge.transform.GetChild(i).GetComponent<Image>().enabled = false;
        }
        DisalbeOxygen = false;
    }
    public void OxygenUpStart()
    {
        Dilling = false;
        StopAllCoroutines();
        StartCoroutine(OxyGenUp());
    }
    IEnumerator OxyGenUp()
    {
        DisalbeOxygen = true;
        for(int i=Count;i<10;i++)
        {
            Count = i;
               yield return new WaitForSeconds(0.1f);
            FrontGauge.transform.GetChild(i).GetComponent<Image>().enabled = true;
        }
    }

}
