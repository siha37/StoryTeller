using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnemoneAI : MonoBehaviour
{
    public Animator anim;
    private bool AI_Runing = true;
    public bool Attacking =false;
    public float MoveSpeed =0f;



    void Start()
    {
        anim = this.GetComponent<Animator>();
    }
    private void Update()
    {
        if (anim.GetBool("ATTACK"))
        {
            this.transform.Translate(new Vector3(MoveSpeed,0,0)*Time.deltaTime);
        }
    }
    public void TriggerEnter(GameObject colhit)//감지 완료
    {
        if (AI_Runing)
        {
            if (!Attacking) // 공격 상태가 아닐때
            {
                float DisX_RL = colhit.transform.position.x - this.transform.position.x;
                if (DisX_RL > 0)
                {
                    this.transform.rotation = Quaternion.Euler(0, -180f, 0);//오
                }
                else
                {
                    this.transform.rotation = Quaternion.Euler(0, 0, 0); //왼
                }
                StartCoroutine(AttackStart());
            }
        }
    }
    public void AttackStop()
    {
        anim.SetBool("ATTACK", false);
        Attacking = false;
    }
    public IEnumerator KnockbackTime(float Plus)
    {
        if (AI_Runing)
        {
            if (this.transform.eulerAngles.y != 0f)
            {
                Plus *= -1;
            }
            Vector3 backPosition = this.transform.position + new Vector3(Plus, 0, 0);
            Vector3 NowPosition = this.transform.position;
            for (float i = 0; i < 1; i += 0.1f)
            {
                yield return new WaitForSeconds(0.003f);
                this.transform.position = Vector3.Lerp(NowPosition, backPosition, i);
            }
        } 
    }
    IEnumerator AttackStart()
    {
        Attacking = true;
        yield return new WaitForSeconds(2f);
        anim.SetBool("ATTACK", true);
    }
    public void EnemyStop(float time)
    {
        AttackStop();
        StopAllCoroutines();
        AI_Runing = false;
        if (time != 0)
        {
            StartCoroutine(StopAI(time));
        }
    }

    IEnumerator StopAI(float time)
    {
        yield return new WaitForSeconds(time);
        AI_Runing = true;
    }
}
