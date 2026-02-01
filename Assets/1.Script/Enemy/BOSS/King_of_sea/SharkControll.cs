using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharkControll : MonoBehaviour
{
    [Header("Prefeb")]
    public GameObject Shark;
    public GameObject Denger;

    [Header("V")]
    public int SponCount;
    public float delayTime;
    public float DestoryTime;
    public bool SharkRuning =false;
    public bool SharkComplete = true;

    private void Start()
    {
        Denger.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (this.transform.childCount == 1 && !SharkComplete && !SharkRuning)
        {
            SharkComplete = true;
        }
    }

    public void RunShark()
    {
        SharkComplete = false;
        SharkRuning = true;
        Denger.SetActive(true);
        StartCoroutine(CreatShark());
    }
    IEnumerator CreatShark()
    {
        GameObject SharkList;
        for(int i=0;i< SponCount;i++)
        {
            yield return new WaitForSeconds(delayTime);
            SharkList = Instantiate(Shark,this.transform);
            Destroy(SharkList, DestoryTime);
        }
        Denger.SetActive(false);
        SharkRuning = false;
    }
}
