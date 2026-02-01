using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnemoneHitBox : MonoBehaviour
{
    public GameObject Mark;
    private GameObject colOBJ;
    AnemoneAI  AnemoneAI;
    private void Start()
    {
        AnemoneAI = this.transform.parent.GetComponent<AnemoneAI>();
    }
    private void Update()
    {
        if (colOBJ != null)
        {
            AnemoneAI.TriggerEnter(colOBJ);
        }
        else
        {
            AnemoneAI.AttackStop();
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            colOBJ = col.gameObject;
            Mark.SetActive(true);
            StartCoroutine(FalseMark());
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
            colOBJ = null;
            Mark.SetActive(false);
            AnemoneAI.AttackStop();
        }
    }
}
