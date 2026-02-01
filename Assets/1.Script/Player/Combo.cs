using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Combo : MonoBehaviour
{
    GameManager myChar;
    
    public TextMeshProUGUI ComboText;
    public TextMeshProUGUI ComboRankText;
    private Animator ComboRtextAn;
    public float ComboTime = 4.5f;
    void Start()
    {
        myChar = GameManager.myChar;
        ComboRtextAn = ComboRankText.GetComponent<Animator>();
    }

    void Update()
    {
        int Mcombo = myChar.MainComboNUM;
        int nowClass = myChar.ComboClass;
        if(Mcombo == 0)
        {
            myChar.ComboClass = 0;
            ComboText.gameObject.SetActive(false);
            ComboRankText.gameObject.SetActive(false);
        }
        else if (Mcombo < 10)      // 하
        {
            ComboText.gameObject.SetActive(true);
            ComboRankText.gameObject.SetActive(true);
            myChar.ComboClass = 1;
        }
        else if(Mcombo < 20) // 중
        {
            myChar.ComboClass = 2;
        }
        else if(Mcombo < 30) // 상
        {
            myChar.ComboClass = 3;
        }
        else                 //최상
        {
            myChar.ComboClass = 4;
        }
        if(nowClass != myChar.ComboClass)
        {
            ClassText();
        }
    }
    public void ClassText()
    {
        ComboRtextAn.SetTrigger("ClassChange");
        switch (myChar.ComboClass)
        {
            case 1:
                ComboRankText.text = "하";
                break;
            case 2:
                ComboRankText.text = "중";
                break;
            case 3:
                ComboRankText.text = "상";
                break;
            case 4:
                ComboRankText.text = "최상";
                break;
            default:
                ComboRankText.text = "";
                break;
        }
    }
    public void ComboUP()
    {
        StopAllCoroutines();
        myChar.MainComboNUM++;
        ComboText.text = myChar.MainComboNUM.ToString();
        StartCoroutine(ComboReset());
        if (myChar.MaxComboNUM < myChar.MainComboNUM)
        {
            myChar.MaxComboNUM = myChar.MainComboNUM;
        }
    }
    IEnumerator ComboReset()
    {
        yield return new WaitForSeconds(ComboTime);
        myChar.MainComboNUM = 0;
        ComboText.text = myChar.MainComboNUM.ToString();
    }
}
