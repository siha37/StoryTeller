using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EndScoreTyping : MonoBehaviour
{
    public TextMeshProUGUI[] AllScoreText = new TextMeshProUGUI[6];
    public float speed =0.1f;
    GameManager myChar;
    private void Start()
    {
        myChar = GameManager.myChar;
        StartCoroutine(Typing()); 
    }
    IEnumerator Typing()
    {
        for(int i=0;i < AllScoreText.Length;i++)
        {
            int Score = myChar.ScoreOutPut(i);
            int J =0;//전
            int P=0;//푼
            int N=0;//냥
            if (Score > 0)
            {
                N = Score / 1000;
                Score -= (N * 1000);
                P = Score / 10;
                Score -= (P * 10);
                J = Score;
            }
            else
            {
                N = Score / 1000;
                Score += (N * 1000);
                P = Score / 10;
                Score += (P * 10);
                J = Score;
                if(N != 0)
                {
                    P *= -1;
                }
                if(P != 0)
                {
                    J *= -1;
                }
            }
            string Money ="";
            if(N != 0)//냥 이 있을 때
            {
                Money += N.ToString() + "냥";
            }
            if (P != 0) //푼이 있을 때
            {
                Money += P.ToString() + "푼";
            }
            if (J != 0)// 전이 없을 때
            {
                Money += J.ToString() + "전";
            }
            if(Money == "")
            {
                Money = "0...";
            }
            string BasicText = AllScoreText[i].text;
            for (int j =0;j< Money.Length; j++)
            {
                AllScoreText[i].text = BasicText +"\n"+ Money.Substring(0, j + 1);
                yield return new WaitForSeconds(speed);
            }
        }
    }
}
