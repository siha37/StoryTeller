using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DorajiAI : MonoBehaviour
{
    Animator anim;
    public DorajiAttackChack AttackCk;
    public bool AttackDelay = false;
    private GameObject hitObj;
    private bool AI_Runing = true;

    void Start()
    {
        anim = this.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!AttackDelay)
        {
            if(hitObj != null)
            {
                Attack(hitObj);
            }
        }
    }
    public void TriggerEnter(GameObject colhit)
    {
        if (AI_Runing)
        {
            if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                float DisX_RL = colhit.transform.position.x - this.transform.position.x;
                if (DisX_RL > 0)
                {
                    this.transform.rotation = Quaternion.Euler(0, -180f, 0);
                }
                else
                {
                    this.transform.rotation = Quaternion.Euler(0, 0, 0);
                }
            } 
        }
    }
    public void Attack(GameObject colhit)
    {
        if (AI_Runing)
        {
            if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Attack") && !AttackDelay)
            {
                AttackDelay = true;
                hitObj = colhit;
                anim.SetTrigger("ATTACK");
                StartCoroutine(delay());
            }
        }
    }
    public IEnumerator delay()
    {
        yield return new WaitForSeconds(2f);
        AttackDelay = false;
    }
    public void Player_Not_Hit()
    {
        hitObj = null;
    }
    public void Damage()
    {
        if(hitObj != null)
        {
            hitObj.GetComponent<PlayerInfo>().Damage(8);
        }
    }
    public void EnemyStop(float time)
    {
        StopAllCoroutines();
        AI_Runing = false;
        if (time != 0)
        {
            StartCoroutine(StopAI(time));
        }
    }
    IEnumerator StopAI(float time)
    {
        AttackDelay = false;
        yield return new WaitForSeconds(time);
        AI_Runing = true;
    }
}
