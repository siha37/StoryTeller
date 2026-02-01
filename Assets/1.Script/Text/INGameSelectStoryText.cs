using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class INGameSelectStoryText : MonoBehaviour
{
    TextMeshPro thisText;
    public List<string> SelectTEXT = new List<string>();
    public float YUp;
    string outputText;
    public int CaF_Chack = -1;
    private void Start()
    {
        thisText = this.GetComponent<TextMeshPro>();
    }
    public void ColPlayer(int NUM)
    {
        CaF_Chack = NUM;
        for (int i=0;i< transform.childCount;i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        outputText = SelectTEXT[NUM];
        StartCoroutine(TextOutPut());
    }
    private IEnumerator TextOutPut()
    {
        string TypingEffect;
        for (int i = 0; i < outputText.Length; i++)
        {
            yield return new WaitForSeconds(0.03f);
            TypingEffect = outputText.Substring(0, i + 1);
            thisText.text = TypingEffect.Replace("\\n", "\n");
        }
        yield return new WaitForSeconds(3f);
        StartCoroutine(TextFade());
    }

    private IEnumerator TextFade()
    {
        Vector3 NowPos = this.transform.position;
        Vector3 TargetPos = this.transform.position + new Vector3(0, YUp, 0);
        Color TargetColor = new Color(thisText.color.r, thisText.color.b, thisText.color.g, 0);
        for (float i = 0; i <= 1; i += 0.1f)
        {
            yield return new WaitForSeconds(0.05f);
            transform.position = Vector3.Lerp(NowPos, TargetPos, i);
            thisText.color = Color.Lerp(Color.black, TargetColor, i);
        }
        thisText.color = new Color(0, 0, 0, 0);
    }
}
