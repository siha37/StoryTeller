using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitChack : MonoBehaviour
{
    public GameObject Hitcol;
    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.tag == "ENEMY")
        {
            Hitcol = col.transform.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (Hitcol != null)
        {
            Hitcol = null;
        }
    }
}
