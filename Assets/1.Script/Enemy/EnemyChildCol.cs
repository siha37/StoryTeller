using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChildCol : MonoBehaviour
{
    private GameObject Mark;
    private bool MarkChack = true;
    private bool PlayerChakc =false;
    private GameObject POBJ;

    private void Start()
    {
        Mark = this.gameObject.transform.GetChild(0).gameObject;
        Mark.SetActive(false);
    }
    private void Update()
    {
        if(PlayerChakc)
        {
            this.transform.parent.GetComponent<EnemyAI>().TriggerEnter(POBJ);
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            PlayerChakc = true;
            Mark.SetActive(true);
            StartCoroutine(FalseMark());
            POBJ = col.gameObject;
        }
    }
    IEnumerator FalseMark()
    {
        yield return new WaitForSeconds(1f);
        Mark.SetActive(false);
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            PlayerChakc = false;
            Mark.SetActive(false);
            this.transform.parent.GetComponent<EnemyAI>().AI_idle = true;
        }
    }
}
