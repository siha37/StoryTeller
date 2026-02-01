using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class INGameStoryText : MonoBehaviour
{
    TextMeshPro thisText;
    public string TEXT;
    public float YUp;
    private BoxCollider2D col;
    public float OutputSpeed =0.03f;
    private void Start()
    {
        thisText = this.GetComponent<TextMeshPro>();
        col = this.GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            StartCoroutine(TextOutPut());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag =="Player")
        {
            col.enabled = false;
            StopAllCoroutines();
            StartCoroutine(TextFade());

        }
    }

    private IEnumerator TextOutPut()
    {
        string TypingEffect;
        for(int i=0;i < TEXT.Length;i++)
        {
            yield return new WaitForSeconds(OutputSpeed);
            TypingEffect = TEXT.Substring(0, i+1);
            thisText.text = TypingEffect.Replace("\\n", "\n");
        }
    }
    private IEnumerator TextFade()
    {
        Vector3 NowPos = this.transform.position;
        Vector3 TargetPos = this.transform.position + new Vector3(0,YUp,0);
        Color TargetColor = new Color(thisText.color.r, thisText.color.b, thisText.color.g, 0);
        for(float i=0;i<=1;i+= 0.1f)
        {
            yield return new WaitForSeconds(0.05f);
            transform.position = Vector3.Lerp(NowPos, TargetPos,i);
            thisText.color = Color.Lerp(Color.black, TargetColor, i);
        }
        thisText.color = new Color(0, 0, 0, 0);
    }
}
