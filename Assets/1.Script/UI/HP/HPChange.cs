using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HPChange : MonoBehaviour
{
    public RectTransform HPBar;
    private float Right = 2760;
    private float HP = 2760;
    private void Start()
    {
        ResetHP();
    }
    private void ResetHP()
    {
        HPBar.offsetMax = new Vector2(Right, 250);
    }

    public void HP_Percent(float NowHP)
    {
        HP = Right * NowHP / 100;
        HPBar.offsetMax = new Vector2(HP, 250);
    }
    public IEnumerator ColorEffect()
    {
        Image Bar = HPBar.GetComponent<Image>();
        Color NowColor = Bar.color;
        for (float i = 0; i < 1; i+=0.05f)
        {
            HPBar.GetComponent<Image>().color = Color.Lerp(NowColor, Color.red,i);
            yield return new WaitForSeconds(0.005f);
        }
        yield return new WaitForSeconds(0.06f);
        for (float i = 0; i < 1; i += 0.01f)
        {
            HPBar.GetComponent<Image>().color = Color.Lerp(Color.red, NowColor, i);
            yield return new WaitForSeconds(0.001f);
        }
    }
}
