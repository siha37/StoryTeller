using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunEnd : MonoBehaviour
{
    private MapRunMode RunMap;
    public PortalCreat Portal;
    private PlayerMove Player;
    private RrewardPortal RewaerdPortal;
    private void Start()
    {
        RunMap = FindObjectOfType<MapRunMode>();
        Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMove>();
        RewaerdPortal = this.transform.GetChild(0).GetComponent<RrewardPortal>();
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            Player.isPlatform = false;
            RunMap.RunMapAble = false;
            //RewaerdPortal.CreatPortal();
            Portal.Creat();  //이후 수정 가능
        }
    }
}
