using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColDamageChackText : MonoBehaviour
{
    public DropObjPeople dropObj;
    public INGameSelectStoryText iNGameSelectStoryText;
    private bool ONEChack = false;
    Animator animPeople;

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (!ONEChack && col.collider.tag == "UNDERGROUND" || !ONEChack && col.collider.tag == "DOWNUNDERGROUND")
        {
            //animPeople = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
            //animPeople.SetFloat("Blend", 1);
            //StartCoroutine(dropObj.AnimOff(animPeople));
            //animPeople.SetBool("STORYING", true);
            iNGameSelectStoryText.ColPlayer(0);
            ONEChack = true;
        }
        if (!ONEChack && col.collider.tag == "Player")
        {
            //animPeople = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
            //animPeople.SetFloat("Blend", 2);
            //animPeople.SetBool("STORYING", true);
            //StartCoroutine(dropObj.AnimOff(animPeople));
            ONEChack = true;
            iNGameSelectStoryText.ColPlayer(1);
        }
    }
}
