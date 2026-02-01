using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JBStoryManager : MonoBehaviour
{
    GameObject TalkUI;
    PlayerInfo PlayerOBJ;
    StageManager StageManager;

    Transform SpownPoint;
    public GameObject WeaponItem;

    private bool First = true;
    private void Start()
    {
        StageManager = GameObject.FindObjectOfType<StageManager>();
        TalkUI = this.transform.GetChild(0).gameObject;
        SpownPoint = this.transform.GetChild(2);
        TalkUI.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player" && First)
        {
            First = false;
            PlayerOBJ = col.gameObject.GetComponent<PlayerInfo>();
            PlayerOBJ.TrunMoveOff();
            PlayerOBJ.AbleMove(0);
            Animator Panim = PlayerOBJ.GetComponent<Animator>();
            Panim.SetBool("MOVE",false);
            Panim.SetBool("JUMP", false);
            Panim.SetBool("JUMPDOWN", false);
            TalkUI.SetActive(true);
        }
    }
    private void Update()
    {
        if(!First && !TalkUI.activeSelf)
        {
            StageManager.StoryEnd = true;
            PlayerOBJ.Off_AbleMove();
        }

        if(TalkUI.GetComponent<SelectTextOutPut>().dex == 7 && SpownPoint.childCount < 1)
        {
            Animator people = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
            people.SetFloat("Blend", 1);
            people.SetBool("STORYING", true);
            StartCoroutine(AnimOff(people));
            Instantiate(WeaponItem, SpownPoint.position,SpownPoint.rotation,SpownPoint);
        }
        if(TalkUI.GetComponent<SelectTextOutPut>().dex == 9)
        {
            Animator people = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
            people.SetFloat("Blend", 2);
            people.SetBool("STORYING", true);
            StartCoroutine(AnimOff(people));
        }
    }
    IEnumerator AnimOff(Animator People)
    {
        yield return new WaitForSeconds(1.5f);
        People.SetBool("STORYING", false);
    }
}
