using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using TMPro;
using UnityEngine.SceneManagement;

namespace BasicText
{
    public enum DAY
    {
        DAY, NIGHT, STORYBEFORE
    }
    public enum EndState
    {
        STORYSELECT, SCENEMOVE, FALSE, DISABLE
    }

    [System.Serializable]
    public class State_Class
    {
        public DAY state;
        public EndState endState;
    }
}

public class TextOutput : MonoBehaviour
{
    private GameManager myChar;
    //데이터를 담을 딕셔터리 선언
    public Dictionary<int, TextOutput> dicTextOutput_Conversation;
    public Dictionary<int, TextOutput> dicTextOutput_Choice;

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

    //Choice  드럽게 많네
    [HideInInspector]
    public int Count;

    [HideInInspector]
    public string Text1;
    [HideInInspector]
    public int EventType1;
    [HideInInspector]
    public int EvnetTypeID1;

    [HideInInspector]
    public string Text2;
    [HideInInspector]
    public int EventType2;
    [HideInInspector]
    public int EvnetTypeID2;

    [HideInInspector]
    public string Text3;
    [HideInInspector]
    public int EventType3;
    [HideInInspector]
    public int EvnetTypeID3;

    [HideInInspector]
    public string Text4;
    [HideInInspector]
    public int EventType4;
    [HideInInspector]
    public int EvnetTypeID4;

    [Header("FileDataV")]
    public string FileName = "null";
    public int dex;
    public int MaxDex =0;
    public int NextType;
    public bool Texting;
    public string JsonLabel = "TextData/";


    [Header("ANIM_V")]
    public List<int> AnimingTextDex= new List<int>();
    public int AnimCount =0;
    public bool Selectanim = false;

    [Header("EndTextData")]
    public string PrimaryOutText =null;
    public string SceneName = null;
    public BasicText.State_Class state;

    [Header("OBJ")]
    public Textput textput;
    public GameObject BookSelectUI;
    public Animator AnimOBJ;



    private void OnEnable()
    {
        myChar = GameManager.myChar;
        this.dicTextOutput_Conversation = new Dictionary<int, TextOutput>();
        this.dicTextOutput_Choice = new Dictionary<int, TextOutput>();
        if (FileName == "null")
        {
            string P_FileName = NameOutPut();
            JsonLabel = "TextData/" +"DAY/"+ myChar.SelectDayNum.ToString() + P_FileName;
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
        var jlist = JsonConvert.DeserializeObject<List<TextOutput>>(oj.text);
        //각각의 내용들을 딕셔너리에 담음
        foreach (var data in jlist)
        {
            this.dicTextOutput_Conversation.Add(data.id, data);
        }
        MaxDex = this.dicTextOutput_Conversation.Count;
        for(int i =0;i< MaxDex;i++)
        {
            if (this.dicTextOutput_Conversation[i+1].EventType == 2)
            {
                Dictionary2INPUT();
                break;
            }
        }

        Texting = false;
        StartCoroutine(DelayTxt());
        ShowText();
    }

    private void Update()
    {
        if (Texting && Input.GetMouseButtonDown(0) || Texting && Input.GetKeyDown(KeyCode.KeypadEnter) || Texting && Input.GetKeyDown(KeyCode.Space))
        {
            if (MaxDex > dex)
            {
                ShowText();
            }
            else if (NextType == 1)
            {
                EndTexting();
            }
        }
    }

    private int ANIMControll()
    {
        if (Selectanim)
        {
            for (int i = 0; i < AnimingTextDex.Count; i++)
            {
                if (AnimingTextDex[i] == dex)
                {
                    AnimOBJ.SetFloat("TYPE", dex);
                    AnimOBJ.SetTrigger("TRIGGER");
                }
            }
        }
        else
        {
            if (AnimingTextDex.Count == 0 || AnimingTextDex.Count <= AnimCount || AnimingTextDex[AnimCount] != dex || this.NextType != 1)
            {
                return 0;
            }
            if (AnimOBJ.gameObject == null)
            {
                Debug.LogError("현재 애니메이션 오브젝트가 존재하지 않습니다");
                return 0;
            }
            AnimOBJ.SetTrigger("TRIGGER");
            AnimCount++;
        }
        return 0;
    }
    public string NameOutPut()
    {
        string str = null;
        switch (state.state)
        {
            case BasicText.DAY.DAY:
                {
                    str = "DAY";
                    break;
                }
            case BasicText.DAY.NIGHT:
                {
                    str = "NIGHT";
                    break;
                }
            case BasicText.DAY.STORYBEFORE:
                {
                    str = "STORYBEFORE";
                    break;
                }
            default:
                {
                    Debug.LogError("현재 대화파일의 이름이 지정되어 있지 않습니다");
                    str = "";
                    break;
                }
        }
        return str;
    }

    private void Dictionary2INPUT()
    {
        string ChoiceJson = JsonLabel + "_Choice";
        var oj2 = Resources.Load(ChoiceJson) as TextAsset;
        var jlist2 = JsonConvert.DeserializeObject<List<TextOutput>>(oj2.text);
        foreach (var data in jlist2)
        {
            this.dicTextOutput_Choice.Add(data.id, data);
        }
    }


    public void ShowText()
    {
        if(AnimOBJ != null)
        {
            ANIMControll();
        }
        if (NextType == 1)
        {
            Texting = false;
            StartCoroutine(DelayTxt());
            textput.TextPut( this.dicTextOutput_Conversation[dex].ch, this.dicTextOutput_Conversation[dex].text);
            NextType = this.dicTextOutput_Conversation[dex].EventType;
            dex = this.dicTextOutput_Conversation[dex].EventID;

        }
        else if(NextType == 2)
        {
            Texting = false;
            List<string> text = new List<string>();
            List<int> NextType = new List<int>();
            List<int> Dex = new List<int>();
            for (int i=0;i<this.dicTextOutput_Choice[dex].Count;i++)
            {
                switch (i)
                {
                    case 0:
                        text.Add(this.dicTextOutput_Choice[dex].Text1); 
                        NextType.Add(this.dicTextOutput_Choice[dex].EventType1);
                        Dex.Add(this.dicTextOutput_Choice[dex].EvnetTypeID1);
                        break;
                    case 1:
                        text.Add(this.dicTextOutput_Choice[dex].Text2);
                        NextType.Add(this.dicTextOutput_Choice[dex].EventType2);
                        Dex.Add(this.dicTextOutput_Choice[dex].EvnetTypeID2);
                        break;
                    case 3:
                        text.Add(this.dicTextOutput_Choice[dex].Text3);
                        NextType.Add(this.dicTextOutput_Choice[dex].EventType3);
                        Dex.Add(this.dicTextOutput_Choice[dex].EvnetTypeID3);
                        break;
                    case 4:
                        text.Add(this.dicTextOutput_Choice[dex].Text4);
                        NextType.Add(this.dicTextOutput_Choice[dex].EventType4);
                        Dex.Add(this.dicTextOutput_Choice[dex].EvnetTypeID4);
                        break;
                    default:
                        break;
                }
            }
            textput.SelectTextPut(text, Dex, NextType);
        }
    }
    

    IEnumerator DelayTxt()
    {
        yield return new WaitForSeconds(0.6f);
        Texting = true;
    }

    public void EndTexting()
    {
        switch (state.endState)
        {
            case BasicText.EndState.STORYSELECT:
                {
                    BookSelectUI.SetActive(true);
                    break;
                }
            case BasicText.EndState.SCENEMOVE:
                {

                    myChar.InoutSceneData(PrimaryOutText, SceneName);
                    SceneManager.LoadScene("Primary");
                    break;
                }
            case BasicText.EndState.FALSE:
                { 

                    break;
                }
            default:
                break;
        }
        this.gameObject.SetActive(false);
    }
}
