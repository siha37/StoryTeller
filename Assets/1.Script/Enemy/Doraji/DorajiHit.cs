using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DorajiHit : MonoBehaviour
{
    private PlayerAttack PAttack;


    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "PLAYERHITBOX")
        {
            PAttack = col.transform.parent.GetComponent<PlayerAttack>();
            PAttack.EnemyList.Add(this.GetComponent<EnemySpec>());
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "PLAYERHITBOX")
        {
            DelList();
        }
    }
    public void DelList()
    {
        for (int i = 0; i < PAttack.EnemyList.Count; i++)
        {
            if (PAttack.EnemyList[i].gameObject == this.gameObject)
            {
                PAttack.EnemyList.RemoveAt(i);
            }
        }
    }
}
