using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Textput : MonoBehaviour
{
    [Header("OBJ")]
    public Image RImage;
    public Image LImage;
    public GameObject TextBox;
    public TextMeshProUGUI Name;
    public TextMeshProUGUI TEXT;
    public GameObject SelectTextBoxBack;
    public GameObject SelectTextBoxPrefeb;
    public TextOutput Textoutput;

    [Header("variable")]
    public float OutInspeed =0.05f;
    Color SuvColor;
    private bool FirstText =true;
    public List<string> CH_Name =  new List<string>();
    public List<Sprite> CH_Image = new List<Sprite>();
    [HideInInspector]
    public bool NowRL;
    private List<Button> SelectButton = new List<Button>();

    public void TextPut(string name, string text)
    {
        if(Name !=null)
        {
            Name.text = name;
        }
        TEXT.text = text;
        //ChangeImage(name,RL);
        //TextputRaL(RL);
    }
    public void SelectTextPut(List<string> text ,List<int> dex,List<int> TypeNUM)
    {
        for (int i=0;i< text.Count;i++)
        {
            SelectButton.Add(Instantiate(SelectTextBoxPrefeb,SelectTextBoxBack.transform).GetComponent<Button>());
            SelectButton[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = text[i];
            //Closure Problem(클로저 문제) 발생 변수 초기화 문제
            int d = dex[i]; 
            int Type = TypeNUM[i];
            SelectButton[i].onClick.AddListener( () =>  CLICK(d, Type));
        }
        CountImagePosition(SelectButton.Count, SelectTextBoxPrefeb.GetComponent<RectTransform>().sizeDelta.y);
    }



    //좌우 이미지 출력 및 애니메이션 구현 함수
    //public void TextputRaL(bool RL)
    //{
    //    if (FirstText)
    //    {
    //        FirstText = false;
    //        if (RL)
    //        {
    //            NowRL = true;
    //            RImage.gameObject.SetActive(true);
    //            StartCoroutine(ColorDown(LImage, Color.white, SuvColor));
    //            StartCoroutine(ColorDown(RImage, SuvColor, Color.white));
    //            StartCoroutine(MOVE(RImage, false));
    //            StartCoroutine(MOVE(LImage, false));
    //        }
    //        else
    //        {
    //            NowRL = false;
    //            LImage.gameObject.SetActive(true);
    //            StartCoroutine(ColorDown(RImage, Color.white, SuvColor));
    //            StartCoroutine(ColorDown(LImage, SuvColor, Color.white));
    //            StartCoroutine(MOVE(RImage, true));
    //            StartCoroutine(MOVE(LImage, true));
    //        }
    //    }
    //    else
    //    {
    //        if (RL && !NowRL)//오른쪽
    //        {
    //            if (!RImage.gameObject.activeSelf)
    //            {
    //                RImage.gameObject.SetActive(true);
    //            }
    //            StartCoroutine(ColorDown(LImage, Color.white, SuvColor));
    //            StartCoroutine(ColorDown(RImage, SuvColor, Color.white));
    //            StartCoroutine(MOVE(RImage, false));
    //            StartCoroutine(MOVE(LImage, false));
    //            NowRL = true;
    //        }
    //        else if (!RL && NowRL)
    //        {
    //            if (!LImage.gameObject.activeSelf)
    //            {
    //                LImage.gameObject.SetActive(true);
    //            }
    //            StartCoroutine(ColorDown(RImage, Color.white, SuvColor));
    //            StartCoroutine(ColorDown(LImage, SuvColor, Color.white));
    //            StartCoroutine(MOVE(RImage, true));
    //            StartCoroutine(MOVE(LImage, true));
    //            NowRL = false;
    //        }
    //    }
    //}
    //IEnumerator MOVE(Image image, bool RL)
    //{
    //    RectTransform tf = image.GetComponent<RectTransform>();
    //    Vector2 nowPos = tf.anchoredPosition;
    //    int num = 100;
    //    Vector2 TargetPos;
    //    if (RL)
    //    {
    //        TargetPos = new Vector2(tf.anchoredPosition.x+num, tf.anchoredPosition.y);
    //    }
    //    else
    //    {
    //        num *= -1;
    //        TargetPos = new Vector2(tf.anchoredPosition.x + num, tf.anchoredPosition.y);
    //    }

    //    for (float i = 0; i < 1; i += 0.1f)
    //    {
    //        tf.anchoredPosition = Vector2.Lerp(nowPos, TargetPos, i);
    //        yield return new WaitForSeconds(OutInspeed);
    //    }
    //}
    //IEnumerator ColorDown(Image image,Color one,Color two)
    //{
    //    for(float i=0; i<1;i+=0.1f)
    //    {
    //       image.color = Color.Lerp(one, two, i);
    //       yield return new WaitForSeconds(OutInspeed);
    //    }
    //}
    //private void ChangeImage(string name, bool rl)
    //{
    //    for (int i = 0; i < CH_Name.Count; i++)
    //    {
    //        if (CH_Name[i] == name)
    //        {
    //            if (rl)
    //            {
    //                RImage.sprite = CH_Image[i];
    //                RImage.GetComponent<RectTransform>().sizeDelta = new Vector2(CH_Image[i].texture.width, CH_Image[i].texture.height);
    //            }
    //            else
    //            {
    //                LImage.sprite = CH_Image[i];
    //                LImage.GetComponent<RectTransform>().sizeDelta = new Vector2(CH_Image[i].texture.width, CH_Image[i].texture.height);
    //            }
    //            break;
    //        }
    //    }
    //}



    //선택지 관련 구현 함수


    private void CountImagePosition(int Count ,float H)
    {
        if (Count % 2 == 0) //짝수
        {
             even(Count, H);
        }
        else //홀수
        {
            odd(Count, H);
        }
    }
    private void odd(int Count,float H) //홀수
    {
        int NUM = (int)Count / 2;
        SelectButton[NUM].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0, 0);
        int COUNT = 1;//y축 변경 시킨 카운트
        for (int i = NUM - 1; i >= 0; i--)
        {
            SelectButton[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, ((H + 1) * -1) * COUNT, 0);
            COUNT++;
        }
        COUNT = 1;
        for (int i = NUM + 1; i < Count; i++)
        {
            SelectButton[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, (H + 1) * COUNT, 0);
            COUNT++;
        }
    }
    private void even(int Count,float H) //짝수
    {
        int NUM = (Count / 2) - 1;
        int COUNT = 1;//y축 변경 시킨 카운트
        SelectButton[NUM].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, (H / 2 + 0.5f) * -1, 0);
        SelectButton[NUM + 1].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, (H / 2 + 0.5f), 0);
        if (Count > 2)
        {
            for (int i = NUM - 1; i >= 0; i--)
            {
                SelectButton[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, ((H + 1) * -1 * COUNT) + ((H / 2 + 0.5f) * -1), 0);
                COUNT++;
            }
            COUNT = 1;
            for (int i = NUM + 2; i < Count; i++)
            {
                SelectButton[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, ((H + 1) * COUNT) + (H / 2 + 0.5f), 0);
                COUNT++;
            }
        }
    }
    public void CLICK(int dex, int Type)
    {
        for (int i = 0; i < SelectButton.Count; i++)
        {
            Destroy(SelectButton[i].gameObject);
        }
        SelectButton.Clear();
        Textoutput.dex = dex;
        Textoutput.NextType = Type;
        Textoutput.Texting = true;
    }
}
