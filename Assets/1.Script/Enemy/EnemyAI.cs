using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Component")]
    private Animator Anim;
    private PlayerFindCol PFindCol;

    [Header("V")]
    public float speed = 3;
    public float Damage = 15;
    public float KnockBackSetting =0;
    public bool AI_idle = true;
    private bool AttackDelay = false;
    private bool Attacking = false;
    public bool Runing_AI = true;
    public float AttackDistance =2.8f;


    private void Start()
    {
        PFindCol = this.transform.GetChild(1).GetComponent<PlayerFindCol>();
        Anim = this.GetComponent<Animator>();
    }
    private void Update()
    {
        if (AI_idle)
        {
            Anim.SetBool("MOVE", false);
        }
        if (Attacking)
        {
            PlayerAttack();
        }
    }
    public void TriggerEnter( GameObject colHit)
    {
        if (Runing_AI)
        {
            float DisX_RL = colHit.transform.position.x - this.transform.position.x;
            float DistanceX = (DisX_RL * DisX_RL) / 2;

            if (!Anim.GetCurrentAnimatorStateInfo(0).IsName("ATTACK"))
            {
                if (!AttackDelay)
                {
                    if (DisX_RL > 0)
                    {
                        this.transform.rotation = Quaternion.Euler(0, -180f, 0);
                    }
                    else
                    {
                        this.transform.rotation = Quaternion.Euler(0, 0, 0);
                    }

                    AI_idle = false;
                    if (DistanceX >= AttackDistance) //걷기 패턴
                    {
                        Anim.SetBool("MOVE", true);
                        if (DisX_RL > 0)
                        {
                            this.transform.position += new Vector3(speed, 0, 0) * Time.deltaTime;
                        }
                        else
                        {
                            this.transform.position += new Vector3(-speed, 0, 0) * Time.deltaTime;
                        }
                    }
                    else //공격 패턴
                    {
                        Anim.SetBool("MOVE", false);
                        if (!AttackDelay)
                        {
                            StartCoroutine(Delay());
                            Anim.SetTrigger("ATTACK");
                        }
                    }
                }
            } 
        }
    }
    public void EnemyStop(float time)
    {
        StopAllCoroutines();
        Runing_AI = false;
        if (time != 0)
        {
            StartCoroutine(StopAI(time));
        }
        if(AttackDelay)
        {
            AttackDelay = false;
        }
    }
    IEnumerator StopAI(float time)
    {
        yield return new WaitForSeconds(time);
        Runing_AI = true;
    }
    public void AttackFrontAnim()
    {
        StartCoroutine(AttackFront());
    }
    IEnumerator AttackFront()
    {
        float distance =1f;
        if (transform.eulerAngles.y == 0f) //왼
        {
            distance *= -1;
        }
        Vector3 TargetVector3 = this.transform.localPosition + new Vector3(distance, 0,0);
        Vector3 NewVector3 = this.transform.localPosition;
        for(float i = 0;i<=1;i+=0.1f)
        {
            yield return new WaitForSeconds(0.02f);
            this.transform.localPosition = Vector3.Lerp(NewVector3, TargetVector3, i);
        }
    }
    IEnumerator Delay()
    {
        AttackDelay = true;
        yield return new WaitForSeconds(1.8f);
        AttackDelay = false;
    }

    public void PlayerAttack()
    {
        if(PFindCol.PlayerOBJ != null)
        {
            if(KnockBackSetting == 0)
            {
                PFindCol.PlayerOBJ.GetComponent<PlayerInfo>().Damage(Damage);
            }
            else
            {
                PFindCol.PlayerOBJ.GetComponent<PlayerInfo>().Damage(Damage, KnockBackSetting);
            }
        }
    }
    public void StartPlayerAttack()
    {
        Attacking = true;
    }
    public void EndPlayerAttack()
    {
        Attacking = false;
    }
}
