using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownHoll : MonoBehaviour
{
    Transform Point;

    private void Start()
    {
        Point = this.transform.GetChild(0);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag =="Player")
        {
            col.GetComponent<PlayerInfo>().Damage(25);
            col.transform.position = Point.position;
        }
    }
}
