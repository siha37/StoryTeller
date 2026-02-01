using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DonDestoryManager : MonoBehaviour
{
    public List<GameObject> DonDestoryOgj = new List<GameObject>();
    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        startDonDstory();
    }
    void startDonDstory()
    {
        for(int i=0;i< DonDestoryOgj.Count;i++)
        {
            if(DonDestoryOgj[i] == null)
            {
                continue;
            }
            DontDestroyOnLoad(DonDestoryOgj[i]);
        }
    }
    public void AllDestory()
    {
        for(int i=0;i< DonDestoryOgj.Count;i++)
        {
            Destroy(DonDestoryOgj[i]);
        }
        Destroy(this.gameObject);
    }
}
