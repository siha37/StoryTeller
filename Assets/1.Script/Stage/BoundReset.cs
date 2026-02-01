using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoundReset : MonoBehaviour
{
    public BoxCollider2D thisCol;
    GameManager myChar;
    private bool RUN =false;
    private void Start()
    {
        myChar = GameManager.myChar;
        thisCol = GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            if (Camera.main.gameObject.GetComponent<MainCameraF>().Bound != thisCol)
            {
                Camera.main.gameObject.GetComponent<MainCameraF>().Bound = thisCol;
                Camera.main.gameObject.GetComponent<MainCameraF>().CameraReset();
                if(this.transform.parent.GetComponent<Animator>())
                {
                    RUN = true;
                }
            }
        }
    }
    private void Update()
    {
        if(RUN)
        {
            Camera.main.gameObject.GetComponent<MainCameraF>().CameraUpdate();
        }
    }

    public void BoundChange()
    {
        Camera.main.gameObject.GetComponent<MainCameraF>().Bound = thisCol;
        Camera.main.gameObject.GetComponent<MainCameraF>().CameraReset();
    }
}
