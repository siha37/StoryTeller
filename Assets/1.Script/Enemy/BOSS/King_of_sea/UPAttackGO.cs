using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UPAttackGO : MonoBehaviour
{
    public float speed;
    public float DestoryTime;

    public float ADamage;
    public float TargetY;
    private Vector3 NowY;

    public int RandomR;

    private Animator anim;
    void Start()
    {
        RandomR = Random.Range(0, 2);
        if (RandomR == 0)
        {
            this.GetComponent<SpriteRenderer>().flipX = true;
        }
        NowY = transform.localPosition;
        TargetY = transform.localPosition.y + TargetY;
        anim = this.GetComponent<Animator>();
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        Vector3 TargetPos= new Vector3(transform.localPosition.x,TargetY, 0f);
        for (float i=0;i<=1;i+=0.1f)
        {
            yield return new WaitForSeconds(speed);
            transform.localPosition = Vector3.Lerp(NowY, TargetPos, i);
        }
       Vector3 DNowY = transform.localPosition;
        TargetPos = new Vector3(transform.localPosition.x, TargetY-0.3f, 0f);
        for (float i=0;i<=1;i+=0.02f)
        {
            yield return new WaitForSeconds(speed*5);
            transform.localPosition = Vector3.Lerp(DNowY, TargetPos, i);
        }
        yield return new WaitForSeconds(DestoryTime);

        for (float i =0;i <= 1;i+=0.1f)
        {
            yield return new WaitForSeconds(speed);
            transform.localPosition = Vector3.Lerp(TargetPos, NowY, i);
        }
        Destroy(this.gameObject);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            col.GetComponent<PlayerInfo>().Damage(ADamage);
        }
    }
}
