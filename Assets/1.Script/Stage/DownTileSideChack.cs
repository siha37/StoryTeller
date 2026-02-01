using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownTileSideChack : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "DOWNUNDERGROUND")
        {
            col.transform.GetComponent<CompositeCollider2D>().isTrigger = true;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "DOWNUNDERGROUND")
        {
            col.transform.GetComponent<CompositeCollider2D>().isTrigger = false ;
        }
    }
}
