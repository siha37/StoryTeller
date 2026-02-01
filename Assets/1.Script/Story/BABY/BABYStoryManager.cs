using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BABYStoryManager : MonoBehaviour
{
    GameObject TalkUI;
    PlayerInfo PlayerOBJ;
    StageManager StageManager;
    GameManager myChar;

    private UnityEngine.Experimental.Rendering.Universal.Light2D GlobalLight;
    private bool First = true;

    private void Start()
    {
        myChar = GameManager.myChar;
        StageManager = GameObject.FindObjectOfType<StageManager>();
        TalkUI = this.transform.GetChild(0).gameObject;
        GlobalLight = GameObject.FindGameObjectWithTag("GLOBALLIGHT").GetComponent<UnityEngine.Experimental.Rendering.Universal.Light2D>();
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
            Panim.SetBool("MOVE", false);
            Panim.SetBool("JUMP", false);
            Panim.SetBool("JUMPDOWN", false);
            TalkUI.SetActive(true);
        }
    }
    private void Update()
    {
        if (!First && !TalkUI.activeSelf)
        {
            StageManager.StoryEnd = true;
            PlayerOBJ.Off_AbleMove();
        }
        if(TalkUI.GetComponent<SelectTextOutPut>().NextType ==  1 && TalkUI.GetComponent<SelectTextOutPut>().dex == 5 && myChar.DAYORNIGHT)
        {
            myChar.DAYORNIGHT = false;
            Animator people = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
            people.SetFloat("Blend",1);
            people.SetBool("STORYING",true);
            StartCoroutine(LightDown(people));
        }
        if(TalkUI.GetComponent<SelectTextOutPut>().NextType ==1 && TalkUI.GetComponent<SelectTextOutPut>().dex == 8)
        {
            Animator people = GameObject.FindGameObjectWithTag("PEOPLE")?.GetComponent<Animator>();
            people?.SetFloat("Blend", 2);
            people?.SetBool("STORYING", true);
            StartCoroutine(AnimOff(people));
        }
    }
    IEnumerator AnimOff(Animator People)
    {
        yield return new WaitForSeconds(1.5f);
        People?.SetBool("STORYING", false);
    }
    IEnumerator  LightDown(Animator anim)
    {
        Color Black = new Color(0.18f, 0.18f, 0.18f);
        Color NowColor = new Color(1,1,1);
        for (float i = 0; i < 1; i+=0.1f)
        {
            GlobalLight.color = Color.Lerp(NowColor, Black,i);
            yield return new WaitForSeconds(0.05f);
        }
        anim.SetBool("STORYING",false);
    }
}
