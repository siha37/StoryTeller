using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DorajiHitChack : MonoBehaviour
{
    public GameObject Mark;
    private GameObject colOBJ;
    private void Update()
    {
        if(colOBJ != null)
        {
            this.transform.parent.GetComponent<DorajiAI>().TriggerEnter(colOBJ);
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
        }
    }
}
