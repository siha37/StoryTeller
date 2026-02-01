using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookScale : MonoBehaviour
{
    public bool Active =false;
    public float BasicScale;
    public float BigScale;
    public bool ing = false;

    private void Start()
    {
        BasicScale = this.transform.localScale.x;
    }
    public void Update()
    {
        if(Active)
        {
            if (!ing)
            {
                StartCoroutine(PLUS());
            }
        }
        else
        {
            if(ing)
            {
                StartCoroutine(MINUS());
            }
        }
    }
    public IEnumerator PLUS()
    {
        ing = true;
        Debug.Log("done");
        Vector3 basic = new Vector3(BasicScale, BasicScale, BasicScale);
        Vector3 Big = new Vector3(BigScale, BigScale, BigScale);
        for(float i =0;i<=1;i+=0.1f)
        {
            Debug.Log(gameObject.name);
            this.transform.localScale = Vector3.Lerp(basic, Big,i);
            yield return new WaitForSeconds(0.01f);
        }
    }
    public IEnumerator MINUS()
    {
        ing = false;
        Vector3 basic = new Vector3(BasicScale, BasicScale, BasicScale);
        Vector3 Big = new Vector3(BigScale, BigScale, BigScale);
        for (float i = 0; i <= 1; i += 0.1f)
        {
            this.transform.localScale = Vector3.Lerp(Big, basic, i);
            yield return new WaitForSeconds(0.01f);
        }
    }

}
