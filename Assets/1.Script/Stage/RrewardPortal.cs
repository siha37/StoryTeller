using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RrewardPortal : MonoBehaviour
{
    public Transform Point;
    public TextMeshPro EText;
    public BoundReset BoxBound;
    private GameObject Playercol;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && Playercol != null)
        {
            BoxBound.BoundChange();
            Playercol.transform.position = Point.position;
            Camera.main.transform.position = new Vector3(Point.position.x, Point.position.y, -30);
        }
    }

    private void OnTriggerStay2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            EText.gameObject.SetActive(true);
            Playercol = col.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            EText.gameObject.SetActive(false);
            Playercol = null;
        }
    }
}
