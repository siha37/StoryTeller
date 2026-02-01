using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponCount : MonoBehaviour
{
    public PlayerAttack Player;
    private int Count = 1;
    public GameObject MotherOBJ;
    public GameObject CountImage;
    public List<GameObject> NowCount;
    private WColorChange WColor;
    private float H;


    private void Start()
    {
        Player = FindObjectOfType<PlayerAttack>();
        NowCount.Add(Instantiate(CountImage, MotherOBJ.transform));
        NowCount[0].GetComponent<RectTransform>().sizeDelta = new Vector2(NowCount[0].GetComponent<RectTransform>().sizeDelta.x, 44);
        WColor = this.GetComponent<WColorChange>();
        WColor.StartBilud();
    }
    public void PLUS()
    {

        if (Player.weaponeList.Count > 1)
        {
            Count = Player.weaponeList.Count;
            H = (44 - Count) / Count;
            for (int i = NowCount.Count; i < Count; i++)
            {
                NowCount.Add(Instantiate(CountImage, MotherOBJ.transform));
            }
            for(int i=0;i<Count;i++)
            {
                NowCount[i].GetComponent<RectTransform>().sizeDelta = new Vector2(NowCount[i].GetComponent<RectTransform>().sizeDelta.x, H);
            }
            CountImagePosition();
        }
    }
    private void CountImagePosition()
    {
        if(NowCount.Count%2 == 0) //짝수
        {
            even();
        }
        else //홀수
        {
            odd();
        }
    }

    private void odd() //홀수
    {
        int NUM = (int)Count / 2;
        NowCount[NUM].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f,0,0);
        int COUNT=1;//y축 변경 시킨 카운트
        for (int i = NUM-1; i >= 0; i--)
        {
            NowCount[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, ((H + 1) * -1) * COUNT, 0);
            COUNT++;
        }
        COUNT = 1;
        for (int i = NUM + 1; i < Count; i++)
        {
            NowCount[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, (H + 1) * COUNT, 0);
            COUNT++;
        }
    }

    private void even() //짝수
    {
        int NUM = (Count / 2)-1;
        int COUNT = 1;//y축 변경 시킨 카운트
        NowCount[NUM].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, (H / 2 + 0.5f) *-1,0);
        NowCount[NUM+1].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, (H / 2 + 0.5f), 0);
        if (Count > 2)
        {
            for (int i = NUM - 1; i >= 0; i--)
            {
                NowCount[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, ((H + 1) * -1 * COUNT) + ((H / 2 + 0.5f) * -1), 0);
                COUNT++;
            }
            COUNT = 1;
            for (int i = NUM + 2; i < Count; i++)
            {
                NowCount[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, ((H + 1) * COUNT)+ (H / 2 + 0.5f), 0);
                COUNT++;
            } 
        }
    }
    public void DestroyList(int n)
    {
        NowCount.RemoveAt(n);
        Count --;
        if(Count == 1)
        {
            NowCount[0].GetComponent<RectTransform>().sizeDelta = new Vector2(NowCount[0].GetComponent<RectTransform>().sizeDelta.x, 44);
            NowCount[0].GetComponent<RectTransform>().anchoredPosition = new Vector3(-53.5f, 0, 0);
        }
        else
        {
            PLUS();
        }
        WColor.ColorChangeStart();
    }
}
