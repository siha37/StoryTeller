using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStart : MonoBehaviour
{
    Animator anim;
    public Animator ParantAnim;
    public bool able = false;
    private void Start()
    {
        anim = this.GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Player" && able)
        {
            anim.SetTrigger("START");
        }
    }
    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.tag == "Player" && able)
        {
            anim.SetTrigger("START");
        }
    }
    public void RunStart()
    {
        ParantAnim.enabled = true;
    }
}
