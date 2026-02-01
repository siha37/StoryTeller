using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class WeaponInformation : MonoBehaviour
{
    public Dictionary<int, WeaponInformation> itemMap;


    [Header("FILEV")]
    public int WeaPoneNUM;
    public new string name;
    public int ItemCategory;
    public int damge;
    public int Durability;
    public float SpownPercent;
    private string JsLabel = "WeaponData";


    private int WeaponeCount;

    [HideInInspector]
    public float WeaponDurability = 1f;
    private SpriteRenderer sprite;
    private Sprite image;
    public int WeaponNUM = 0;

    [Header("RedomWeaPone")]
    public List<int> WeaPoneAble = new List<int>();
    public List<float> WeaponePercent = new List<float>();
    public float TotalPercent;
    public float rendom;
    private void Start()
    {
        sprite = this.GetComponent<SpriteRenderer>();
        if (WeaPoneNUM == 0)
        {
            this.itemMap = new Dictionary<int, WeaponInformation>();
            var oj = Resources.Load(JsLabel) as TextAsset;
            //상단에 using Newtonsoft.Json; 추가하셔야합니다.
            var jlist = JsonConvert.DeserializeObject<List<WeaponInformation>>(oj.text);
            //각각의 내용들을 딕셔너리에 담음
            foreach (var data in jlist)
            {
                this.itemMap.Add(data.WeaPoneNUM, data);
            }
            for(int i=0;i<WeaPoneAble.Count;i++)
            {
                TotalPercent += this.itemMap[WeaPoneAble[i]].SpownPercent;
                if(i != 0)
                {
                    WeaponePercent.Add(WeaponePercent[i - 1] + this.itemMap[WeaPoneAble[i]].SpownPercent);
                }
                else
                {
                    WeaponePercent.Add(this.itemMap[WeaPoneAble[i]].SpownPercent);
                }
            }
            rendom = Random.Range(0, TotalPercent);
            for(int i=0;i<WeaponePercent.Count;i++)
            {
                if(i!=0)
                {
                    if(rendom > WeaponePercent[i-1] && rendom <= WeaponePercent[i])
                    {
                        image = Resources.Load<Sprite>("WeaponItem/" + this.itemMap[WeaPoneAble[i]].name);
                        sprite.sprite = image;
                        WeaponNUM = WeaPoneAble[i];
                        break;
                    }
                }
                else
                {
                    if (rendom <= WeaponePercent[i]) 
                    { 
                        image = Resources.Load<Sprite>("WeaponItem/" + this.itemMap[WeaPoneAble[i]].name);
                        sprite.sprite = image;
                        WeaponNUM = WeaPoneAble[i];
                        break;
                    }
                }
            }
        }
    }
}
