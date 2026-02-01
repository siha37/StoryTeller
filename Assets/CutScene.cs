using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class CutSceneData
{
   public string text;
    public Sprite image;
}

public class CutScene : MonoBehaviour
{
    public List<CutSceneData> CutData = new List<CutSceneData>();
    public int Count = 0;
    public Image image;
    private PlayerInfo Playerinfo;
    public TextMeshProUGUI text;
    private void Start()
    {
        if(GameObject.FindGameObjectWithTag("Player"))
        {
            Playerinfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInfo>();
            Playerinfo.AbleMove(0);
        }
        inputdata();
    }
    private void OnEnable()
    {
        if (GameObject.FindGameObjectWithTag("Player"))
        {
            Playerinfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInfo>();
            Playerinfo.AbleMove(0);
        }
        inputdata();
    }
    private void Update()
    {
        if (Playerinfo == null &&GameObject.FindGameObjectWithTag("Player"))
        {
            Playerinfo = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInfo>();
            Playerinfo.AbleMove(0);
        }
        if (Input.anyKeyDown)
        {
            Count++;
            inputdata();
        }
    }
    void inputdata()
    {
        if (CutData.Count <= Count)
        {
            Playerinfo.Off_AbleMove();
            this.gameObject.SetActive(false);
        }
        else
        {
            image.sprite = CutData[Count].image;
            text.text = CutData[Count].text;
        }
    }
}
