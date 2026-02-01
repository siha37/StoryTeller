using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using TMPro;
using UnityEngine.SceneManagement;

public class FightTextOutPut : MonoBehaviour
{
    private GameManager myChar;
    //데이터를 담을 딕셔터리 선언
    public Dictionary<int, FightTextOutPut> dicTextOutput_Conversation;

    //엑셀데이터에서 만든 변수 선언
    [HideInInspector]
    public int id;
    [HideInInspector]
    public int RaL;
    [HideInInspector]
    public string ch;

    //Conversation
    [HideInInspector]
    public string text;
    [HideInInspector]
    public int EventType;
    [HideInInspector]
    public int EventID;

    [Header("FileDataV")]
    public string FileName = "null";
    public int dex;
    public int MaxDex = 0;
    public int NextType;
    public bool Texting;
    public string JsonLabel = "TextData/";

    public TextMeshProUGUI TEXT;
    public TextMeshPro TEXT2;

    [Header("ANIM_V")]
    public List<int> AnimingTextDex = new List<int>();
    public int AnimCount = 0;
    private Animator People;

    [Header("EndTextData")]
    public string PrimaryOutText = null;
    public string SceneName = null;
    public SelectText.State_Class state;

    private void OnEnable()
    {
        if (TEXT2 == null)
        {
            TEXT = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        }
        myChar = GameManager.myChar;
        this.dicTextOutput_Conversation = new Dictionary<int, FightTextOutPut>();
        if (FileName == "null")
        {
            Debug.LogError(this.gameObject.name + "파일 이름에 문제 있음 잘 좀 적어");
        }
        else
        {
            JsonLabel = "TextData/" + FileName;
        }
        this.dex = 1;
        this.NextType = 1;
        string ConversationJson = JsonLabel + "_Conversation";
        var oj = Resources.Load(ConversationJson) as TextAsset;
        //상단에 using Newtonsoft.Json; 추가하셔야합니다.
        var jlist = JsonConvert.DeserializeObject<List<FightTextOutPut>>(oj.text);
        //각각의 내용들을 딕셔너리에 담음
        foreach (var data in jlist)
        {
            this.dicTextOutput_Conversation.Add(data.id, data);
        }
        MaxDex = this.dicTextOutput_Conversation.Count;
    }


    public IEnumerator ShowText(int dex,float AnimNUM)
    {
        People = GameObject.FindGameObjectWithTag("PEOPLE")?.GetComponent<Animator>();
        if (!TEXT2)
        {
            TEXT.text = dicTextOutput_Conversation[dex].text;
        }
        else
        {
            TEXT2.text = dicTextOutput_Conversation[dex].text;
        }
        People?.SetFloat("Blend",AnimNUM);
        People?.SetBool("STORYING", true);
        yield return new WaitForSeconds(2.5f);
        People?.SetBool("STORYING", false); 
        if (!TEXT2)
        {
            TEXT.text = "";
        }
        else
        {
            TEXT2.text = "";
        }
    }
    public IEnumerator ShowText(int dex1,int dex2, float AnimNUM)
    {
        People?.SetFloat("Blend", AnimNUM);
        People?.SetBool("STORYING",true);
        for (int i =dex1;i<=dex2;i++)
        {
            if (!TEXT2)
            {
                TEXT.text = dicTextOutput_Conversation[i].text;
            }
            else
            {
                TEXT2.text = dicTextOutput_Conversation[i].text;
            }
            yield return new WaitForSeconds(2.5f);
        }
        People?.SetBool("STORYING", false);
        if (!TEXT2)
        {
            TEXT.text = "";
        }
        else
        {
            TEXT2.text = "";
        }
    }

}
