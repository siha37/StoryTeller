using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RebbitTalkChack : MonoBehaviour
{
    public GameObject TalkUI;
    PlayerInfo PlayerOBJ;
    private  bool First = true;
    public GameObject anim;
    public BossStart bosscol;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player" && First)
        {
            PlayerOBJ = col.gameObject.GetComponent<PlayerInfo>();
            PlayerOBJ.TrunMoveOff();
            PlayerOBJ.AbleMove(0);
            Animator Panim = PlayerOBJ.GetComponent<Animator>();
            Panim.SetBool("MOVE", false);
            Panim.SetBool("JUMP", false);
            Panim.SetBool("JUMPDOWN", false);
            TalkUI.SetActive(true);
            First = false;
        }
    }
    private void Update()
    {
        if(!First)
        {
            if (!TalkUI.activeSelf)
            {
                if(bosscol != null)
                {
                    bosscol.able = true;
                }
                if(anim != null)
                {
                    anim.SetActive(false);
                }
                PlayerOBJ.Off_AbleMove();
            }
        }
    }
}
