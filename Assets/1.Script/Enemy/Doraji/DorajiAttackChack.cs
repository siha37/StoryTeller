using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DorajiAttackChack : MonoBehaviour
{
    private DorajiAI AI;
    private void Start()
    {
        AI = this.transform.parent.GetComponent<DorajiAI>();
    }
    private void OnTriggerStay2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            AI.Attack(col.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if(col.tag =="Player")
        {
            AI.Player_Not_Hit();
        }
    }
}
