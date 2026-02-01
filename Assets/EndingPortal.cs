using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingPortal : MonoBehaviour
{
    private GameObject Player;
    private DonDestoryManager destoryManager;
    public string SceneName;
    public bool first = false;
    public GameObject CutScene;
    public GameObject yongwang;
    public bool CutSceneend =false;
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag =="Player")
        {
            first = true;
            CutScene.SetActive(true);
            yongwang.SetActive(false);
            Player = col.gameObject;
        }
    }
    private void Update()
    {
        //if(Player != null)
        //{
        //    if(Input.GetKeyDown(KeyCode.E))
        //    {
        //        first = true;
        //        CutScene.SetActive(true);
        //        yongwang.SetActive(false);
        //    }
        //}
        Debug.Log(CutScene.activeSelf);
        if(first && !CutScene.activeSelf && !CutSceneend)
        {
            ENd();
            CutSceneend = true;
        }
    }
    public void ENd()
    {
        Debug.Log("end");
        destoryManager = GameObject.FindObjectOfType<DonDestoryManager>();
        SceneManager.LoadScene(SceneName);
        destoryManager.AllDestory();
    }
}
