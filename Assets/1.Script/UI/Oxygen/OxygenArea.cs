using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OxygenArea : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            col.transform.parent.GetChild(2).GetChild(3).GetComponent<OxygenGaugeChack>().OxygenUpStart();
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            col.transform.parent.GetChild(2).GetChild(3).GetComponent<OxygenGaugeChack>().OxygenDownStart();
        }
    }
}
