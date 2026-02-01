using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TigerRunMap : MonoBehaviour
{

    Animator anim;
    public GameObject Point;
    public Image FadeInOut;

    public Animator RunAnim;
    private void Start()
    {
        anim = this.GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Player")
        {
            anim.SetTrigger("ATTACK");
            StartCoroutine(End(col.gameObject));
        }
    }
    IEnumerator End(GameObject player)
    {
        yield return new WaitForSeconds(1f);
        Color NowColor = FadeInOut.color;
        for(float i=0;i<1;i+=0.05f)
        {
            FadeInOut.color = Color.Lerp(NowColor,Color.black,i);
            yield return new WaitForSeconds(0.05f);
        }
        RunAnim.SetTrigger("END");
        player.transform.position = Point.transform.position;
        for (float i=0;i<1; i += 0.05f)
        {
            FadeInOut.color = Color.Lerp(Color.black, NowColor, i);
            yield return new WaitForSeconds(0.05f);
        }
    }
}
