using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DayText : MonoBehaviour
{
    GameManager myChar;
    
    public Image BlackScreen;

    public TextMeshProUGUI DayLabel;
    public TextMeshProUGUI NEXTtext;


    private bool FadeEnd = false;
    public float FadeSpeed =0.005f;
    public float PlusValue = 0.1f;

    private AsyncOperation op;
    private bool LodingChack = false;

    public List<string> nextScene = new List<string>();

    // Start is called before the first frame update
    void Awake()
    {
        myChar = GameManager.myChar;
        if (myChar.OtherText == null)
        {
            if (myChar.SelectDayNum != 0)
            {
                DayLabel.text = myChar.SelectDayNum.ToString() + "일차";
            }
            else
            {
                DayLabel.text = "";
            }
            StartCoroutine(LoadScene(nextScene[myChar.SelectDayNum]));
        }
        else
        {
            DayLabel.text = myChar.OtherText;
            StartCoroutine(LoadScene(myChar.OtherScene));
        }

        StartCoroutine(FadeINScreen());
        StartCoroutine(FadeIn());
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.anyKeyDown && FadeEnd && LodingChack)
        {
            StartCoroutine(FadeOUTScreen());
        }
    }
    IEnumerator FadeINScreen()
    {
        for(float i =1;i>= 0;i-= PlusValue)
        {
            BlackScreen.color = new Color(0,0,0,i);
            yield return new WaitForSeconds(FadeSpeed);
        }
        FadeEnd = true;
    }
    IEnumerator FadeOUTScreen()
    {
        for (float i = 0; i < 1; i += PlusValue)
        {
            BlackScreen.color = new Color(0, 0, 0, i);
            yield return new WaitForSeconds(FadeSpeed);
        }
        op.allowSceneActivation = true;
    }

    IEnumerator FadeIn()
    {
        for (float i = 1; i >= 0; i -= PlusValue)
        {
            NEXTtext.color = new Color(1, 1, 1, i);
            yield return new WaitForSeconds(FadeSpeed);
        }
        StartCoroutine(FadeOut());
    }
    IEnumerator FadeOut()
    {
        for (float i = 0; i <= 1; i += PlusValue)
        {
            NEXTtext.color = new Color(1, 1, 1, i);
            yield return new WaitForSeconds(FadeSpeed);
        }
        StartCoroutine(FadeIn());
    }

    IEnumerator LoadScene(string NextScene)
    {
        yield return null;
        op = SceneManager.LoadSceneAsync(NextScene);
        op.allowSceneActivation = false;
        //float timer = 0.0f;
        while(!op.isDone)
        {
            yield return null;
            NEXTtext.text = "로딩 중~";
            if (op.progress >= 0.9f)
            {
                LodingChack = true;
                NEXTtext.text = "아무 키나 눌러주세요~";
                yield break; 
            }
        }
    }
}

