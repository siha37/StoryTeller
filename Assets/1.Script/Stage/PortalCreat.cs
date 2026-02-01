using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace PortalSetting
{
    public enum PortalType
    {
        ElitNomal,
        ElitHard,
        StorySelect,
        Hill,
        Boss,
        Basic
    }

    [System.Serializable]
    public class PortalTypeList
    {
        public PortalType portalType;
    }
}
public class PortalCreat : MonoBehaviour
{
    [Header("LIST")]
    public List<PortalSetting.PortalTypeList> PortalTypeList = new List<PortalSetting.PortalTypeList>();
    public List<int> ConfirmationNUM = new List<int>();
    public List<GameObject> PortalParticle = new List<GameObject>();
    public List<GameObject> PortalPoint = new List<GameObject>();

    [Header("OBJ")]
    public GameObject PointPrefeb;

    [Header("V")]
    public bool PAwake;
    private bool Creating = false;
    GameManager myChar;

    private void Start()
    {
        myChar = GameManager.myChar;
        if(myChar.PortalTypeList.Count != 0)
        {
            ConfirmationNUM.Clear();
            PortalTypeList.Clear();
            for (int i=0;i< myChar.ConfirmationNUM.Count;i++)
            {
                PortalSetting.PortalTypeList list = myChar.PortalTypeList[i];
                int num = myChar.ConfirmationNUM[i];
                ConfirmationNUM.Add(num);
                PortalTypeList.Add(list);
            }
        }
        if (PAwake)
        {
            Creat();
        }
    }
    public void Creat()
    {
        if (!Creating) 
        {
            if(GameObject.FindObjectOfType<HillMapBeforePortal>())
            {
                GameObject.FindObjectOfType<HillMapBeforePortal>().SceneDataInput();
            }
            else
            {
                myChar.PortalTypeList.Clear();
                myChar.ConfirmationNUM.Clear();
            }
            Creating = true;
            for (int i = 0; i < PortalTypeList.Count; i++)
            {
                PortalPoint.Add(Instantiate(PointPrefeb, this.transform));
                PortalPoint[i].transform.position += new Vector3(i * 6, 0, 0);
            }
            for (int i = 0; i < PortalTypeList.Count; i++)
            {
                int NUM = (int)PortalTypeList[i].portalType;
                GameObject Particle = PortalParticle[NUM];
                PortalPoint[i].name = PortalPoint[i].GetComponent<PortalPointSetting>().SceneNameInput((int)PortalTypeList[i].portalType, ConfirmationNUM[i]);
                Instantiate(Particle, PortalPoint[i].transform);
            } 
        }
    }

    public void AllRemove()
    {
        for(int i=0;i<PortalPoint.Count;i++)
        {
            Destroy(PortalPoint[i]);
        }
        PortalPoint.Clear();
    }

    public void RandomPortalCreat() //완전랜덤 포탈 변경
    {
        Creating = true;
        if (!Creating)
        {
            for (int i = 0; i < PortalPoint.Count; i++)
            {
                int PortalRandom = Random.Range(0, PortalParticle.Count);
                Instantiate(PortalParticle[PortalRandom], PortalPoint[i].transform);
            }
        }
    }
}
