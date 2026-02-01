using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public enum WeaponCategoryNUM {BASIC,SILM,HEAVY}


 
public class WeaponCategory : MonoBehaviour
{
    
    public Dictionary<int, WeaponCategory> itemMap;
    public PlayerAttack pAttack;


    public int WeaPoneNUM;
    public new string name;
    public int ItemCategory;
    public int damge;
    public int Durability;
    public float SpownPercent;

    private bool colChack =false;
    private GameObject colObj;
    private string JsLabel = "WeaponData";

    private void Awake()
    {
        this.itemMap = new Dictionary<int, WeaponCategory>();
        var oj = Resources.Load(JsLabel) as TextAsset;
        //상단에 using Newtonsoft.Json; 추가하셔야합니다.
        var jlist = JsonConvert.DeserializeObject<List<WeaponCategory>>(oj.text);

        //각각의 내용들을 딕셔너리에 담음
        foreach (var data in jlist)
        {
            this.itemMap.Add(data.WeaPoneNUM, data);
        }
    }
    void Start()
    {
        Debug.Log(itemMap);
        pAttack = this.GetComponent<PlayerAttack>(); 
        pAttack.pickWeapon(itemMap[0].WeaPoneNUM, itemMap[0].ItemCategory, itemMap[0].damge, itemMap[0].name, itemMap[0].Durability, 1);

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && colChack)
        {
            colChack = false; 
            WeaponInformation WObj = colObj.GetComponent<WeaponInformation>();
            int num = WObj.WeaponNUM;
            pAttack.pickWeapon(itemMap[num].WeaPoneNUM, itemMap[num].ItemCategory, itemMap[num].damge, itemMap[num].name, itemMap[num].Durability, WObj.WeaponDurability);
            Destroy(colObj);
        }
    }
    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.tag == "WEAPON")
        {
            colChack = true;
            col.transform.GetChild(0).gameObject.SetActive(true);
            colObj = col.transform.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "WEAPON")
        {
            colChack = false;
            col.transform.GetChild(0).gameObject.SetActive(false);
        }
    }
}
