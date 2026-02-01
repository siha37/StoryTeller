using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class StageManager : MonoBehaviour
{
    [Header("TYPE")]
    public bool AllDestory;
    public bool Story;


    public GameObject EnemyCount;
    private GameManager myChar;
    public PortalCreat Portal;
    public GameObject HardStage;
    private DonDestoryManager DestoryManager;
    public bool PlayerLightOnOff;
    public AudioClips.Type Audiotype;

    public bool INSEA=false;

    [HideInInspector]
    public bool StoryEnd = false;
    private void Start()
    {
        DestoryManager = GameObject.FindObjectOfType<DonDestoryManager>();
    }
    private void FixedUpdate()
    {
        myChar = GameManager.myChar;
    }
    private void Update()
    {
        if(INSEA)
        {
            INSEA = false;
            GameObject.FindObjectOfType<OxygenGaugeChack>().OxygenDownStart();
        }
        if(AllDestory)
        {
            if(EnemyCount.transform.childCount == 0)
            {
                if(HardStage != null)
                {
                    HardStage.SetActive(true);
                }
                Portal.Creat();
            }
        }
        if(Story)
        {
            if(StoryEnd)
            {
                Portal.Creat();
            }
        }
    }
    public void Complete()
    {
        DestoryManager.AllDestory();
        SceneManager.LoadScene("StageEnd");
    }

}
