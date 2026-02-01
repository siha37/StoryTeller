using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnemoneAttack : MonoBehaviour
{
    AnemoneAI AnemoneAI;
    private void Start()
    {
        AnemoneAI = this.transform.parent.GetComponent<AnemoneAI>();
    }
    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.tag == "Player"&& AnemoneAI.anim.GetBool("ATTACK"))
        {
            if (!col.GetComponent<PlayerInfo>().invincible)
            {
                AnemoneAI.AttackStop();
                StartCoroutine(AnemoneAI.KnockbackTime(1.8f));
            }
            col.GetComponent<PlayerInfo>().Damage(15);
        }
    }
}
