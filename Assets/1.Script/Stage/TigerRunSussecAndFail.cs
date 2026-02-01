using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TigerRunSussecAndFail : MonoBehaviour
{
    INGameSelectStoryText selectStoryText;
    private Animator Peopleanim = null;
    private void Start()
    {
        selectStoryText = this.GetComponent<INGameSelectStoryText>();
        if(GameObject.FindGameObjectWithTag("PEOPLE") != null)
        {
            Peopleanim = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
        }
    }
    private void Update()
    {
        if (Peopleanim == null && GameObject.FindGameObjectWithTag("PEOPLE") != null)
        {
            Peopleanim = GameObject.FindGameObjectWithTag("PEOPLE").GetComponent<Animator>();
        }
        if (selectStoryText.CaF_Chack == 0)
        {
            StartCoroutine(startanim(1));
        }
        else if(selectStoryText.CaF_Chack == 1)
        {
            StartCoroutine(startanim(2));
        }
    }
    IEnumerator startanim(int num)
    {
        Peopleanim.SetFloat("Blend",num);
        Peopleanim.SetBool("STORYING",true);
        yield return new WaitForSeconds(3f);
        Peopleanim.SetBool("STORYING", false);
    }
}
