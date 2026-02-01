using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemShop : MonoBehaviour
{
    public GameObject Counter;
    public GameObject ETEXT;
    public GameObject TEXT;
    public GameObject Item;
    public GameObject Particle;
    public float Distance;

    private bool First = true;
    private bool ChackPlayer = false;

    private void Start()
    {
        TEXT.SetActive(false);
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && ChackPlayer && First)
        {
            TEXT.SetActive(true);
            StartCoroutine(DisableCanvas());
            for(int i=0;i<3;i++)
            {
                GameObject InPar = Instantiate(Particle, Counter.transform.position +new Vector3(Distance*i+1,0f,0f),Particle.transform.rotation,this.gameObject.transform);
                Destroy(InPar, 1f);
                Instantiate(Item, Counter.transform.position + new Vector3(Distance * i + 1, 0f, 0f),Item.transform.rotation, Counter.transform);
            }
            First = false;
        }
        if (Counter.transform.childCount != 3)
        {
            for(int i=0;i<Counter.transform.childCount;i++)
            {
                Destroy(Counter.transform.GetChild(i).gameObject);
            }
        }

    }
    IEnumerator DisableCanvas()
    {
        yield return new WaitForSeconds(2.5f);
        TEXT.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            ETEXT.SetActive(true);
            ChackPlayer = true;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            ETEXT.SetActive(false);
            ChackPlayer = false;
        }
    }
}
