using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFindCol : MonoBehaviour
{
    public GameObject PlayerOBJ;
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag == "Player")
        {
            PlayerOBJ = col.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if(col.gameObject.tag == "Player")
        {
            PlayerOBJ = null;
        }
    }
}
