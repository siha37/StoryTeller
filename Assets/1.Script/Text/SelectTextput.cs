using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace SelectButtonCless
{
 
    [System.Serializable]
    public class RandomSelect
    {
       public int NUM;
        public int Percent;
    }
}


public class SelectTextput : MonoBehaviour
{
    [Header("OBJ")]
    public GameObject TextBox;
    public TextMeshProUGUI Name;
    public TextMeshProUGUI TEXT;
    public GameObject SelectTextBoxBack;
    public GameObject SelectTextBoxPrefeb;
    public SelectTextOutPut Textoutput;

    [Header("variable")]
    public float OutInspeed = 0.05f;
    [Header("LIST")]
    public List<SelectButtonCless.RandomSelect> randomSelect = new List<SelectButtonCless.RandomSelect>();
    [HideInInspector]
    public bool NowRL;
    private List<Button> SelectButton = new List<Button>();

    public void TextPut(bool RL, string name, string text)
    {
        if (Name != null)
        {
            Name.text = name;
        }
        TEXT.text = text;
        //ChangeImage(name,RL);
        //TextputRaL(RL);
    }
    public void SelectTextPut(List<string> text, List<int> dex, List<int> TypeNUM)
    {
        for (int i = 0; i < text.Count; i++)
        {
            SelectButton.Add(Instantiate(SelectTextBoxPrefeb, SelectTextBoxBack.transform).GetComponent<Button>());
            SelectButton[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = text[i];
            //Closure Problem(클로저 문제) 발생 변수 초기화 문제
            int d = dex[i];
            int Type = TypeNUM[i];
            SelectButton[i].onClick.AddListener(() => CLICK(d, Type));
        }
        CountImagePosition(SelectButton.Count, SelectTextBoxPrefeb.GetComponent<RectTransform>().sizeDelta.y);
    }



    private void CountImagePosition(int Count, float H)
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
    private void odd(int Count, float H) //홀수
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
    private void even(int Count, float H) //짝수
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
        if (randomSelect.Count != 0)
        {
            dex = RandomSelect(dex);
        }
        SelectButton.Clear();
        Textoutput.dex = dex;
        Textoutput.NextType = Type;
        Textoutput.Texting = true;
        Textoutput.ShowText();
    }
    //확율 적용 RandomSelectNUM의 Count가 0일 경우 무시
    private int RandomSelect(int dex)
    {
        for (int i = 0; i < randomSelect.Count; i++)
        {
            if (dex == randomSelect[i].NUM)
            {
                int random = Random.Range(0, 100);
                if (random > randomSelect[i].Percent)
                {
                    dex++;
                    return dex;
                }
            }
        }
        return dex;
    }


}
