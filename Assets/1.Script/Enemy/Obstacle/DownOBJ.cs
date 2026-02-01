using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownOBJ : MonoBehaviour
{
    public bool Downfull =true;
    RaycastHit2D hit;
    public float Distance;
    public float DropSpeed =2;
    Rigidbody2D rd;
    private void Start()
    {
        rd = this.GetComponent<Rigidbody2D>();
        rd.gravityScale = 0;
    }
    private void Update()
    {
        Debug.DrawRay(transform.position,transform.up*Distance,Color.red);
        hit = Physics2D.Raycast(transform.position,transform.up, Distance,LayerMask.GetMask("PLAYER","FLOOR"));
        if(hit)
        {
            if (hit.transform.tag =="Player" || hit.transform.tag =="PlayerChild")
            {
                rd.gravityScale = DropSpeed;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if(col.collider.tag =="Player" && Downfull)
        {
            col.collider.gameObject.GetComponent<PlayerInfo>().Damage(25);
        }
        if(col.collider.tag == "UNDERGROUND" || col.collider.tag == "DOWNUNDERGROUND")
        {
            Downfull = false;
            Destroy(this.gameObject, 1.3f);
        }
    }
}
