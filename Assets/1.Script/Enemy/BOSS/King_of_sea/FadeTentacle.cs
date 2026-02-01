using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeTentacle : MonoBehaviour
{
    SpriteRenderer thisSprite;
    public float FadeSpeed;
    public Color MainColor;
    public Color TargetColor;
    private void Start()
    {
        thisSprite = this.GetComponent<SpriteRenderer>();
        thisSprite.color = TargetColor;
    }
    private void OnEnable()
    {
        StartCoroutine(FADEIN());
    }
    IEnumerator FADEIN()
    {
        for (float i=0;i<MainColor.a;i+= 0.1f)
        {
            yield return new WaitForSeconds(FadeSpeed);
            thisSprite.color = new Color(MainColor.r, MainColor.g, MainColor.b, i);
        }
        StartCoroutine(FADEOUT());
    }
    IEnumerator FADEOUT()
    {
        for (float i = MainColor.a; i > 0; i -= 0.1f)
        {
            yield return new WaitForSeconds(FadeSpeed);
            thisSprite.color = new Color(TargetColor.r, TargetColor.g, TargetColor.b, i);
        }
        StartCoroutine(FADEIN());
    }
}
