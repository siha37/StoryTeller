using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thorn : MonoBehaviour
{

    private GameObject PlayerOBJ;

    private void LateUpdate()
    {
        if(PlayerOBJ != null)
        {
            PlayerOBJ.GetComponent<PlayerInfo>().Damage(15);
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            PlayerOBJ = col.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            PlayerOBJ = null;
        }
    }
}
