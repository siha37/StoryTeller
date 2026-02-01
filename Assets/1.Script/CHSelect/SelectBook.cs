using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class SelectBook : MonoBehaviour
{

    RaycastHit2D hit;
    GameObject BeforeGameObject;
    GameManager myChar;

    [Header("Scale")]
    public float PlusScale;

    private BookScale bookscale;

    private void Start()
    {
        myChar = GameManager.myChar;
    }

    private void Update()
    {
        Vector2 Mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Ray2D ray = new Ray2D(Mouse, Vector2.zero);
        hit = Physics2D.Raycast(ray.origin, ray.direction);
        if (hit.collider != null && hit.transform.tag == "DAYBOOK")
        {
            if(bookscale != null && bookscale != hit.collider.gameObject.GetComponent<BookScale>())
            {
                bookscale.Active = false;
            }
            bookscale = hit.collider.gameObject.GetComponent<BookScale>(); 
            bookscale.BigScale = bookscale.BasicScale + PlusScale;
            bookscale.Active = true;
            if (Input.GetMouseButtonDown(0))
            {
                myChar.InoutSceneData();
                myChar.SelectDayNum = int.Parse(hit.transform.name);
                SceneManager.LoadScene("Primary");
            }
        }
        else
        {
            if(bookscale != null)
            {
                bookscale.Active = false;
                bookscale = null;
            }
        }
    }
}
