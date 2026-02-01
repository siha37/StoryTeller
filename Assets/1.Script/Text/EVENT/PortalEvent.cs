using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalEvent : MonoBehaviour
{
    public PortalCreat[] portalCreat;

    private void Start()
    {
        portalCreat = GameObject.FindObjectsOfType<PortalCreat>();
    }
    void ActiveBasic()
    {
        if(portalCreat.Length != 1)
        {
            Debug.LogError("현재 LIST에 들어간 포탈의 개수는 여러개 입니다. 실행함수가 잘못되었습니다.");
        }
        portalCreat[0].Creat();
    }
    void ActiveAll()
    {
        for(int i=0;i<portalCreat.Length; i++)
        {
            portalCreat[i].Creat();
        }
    }
    void ActiveRange(int min,int max)
    {
        if(min < 0 && max >= portalCreat.Length)
        {
            Debug.LogError("포탈범위생성 함수에서 들어가는 인수범위가 잘못되었습니다");
        }
        for (int i = 0; i < portalCreat.Length; i++)
        {
            if (min < i && max >i)
            {
                portalCreat[i].Creat();
            } 
        }
    }
}
