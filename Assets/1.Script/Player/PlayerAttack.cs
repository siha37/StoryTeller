using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class WeaponeList
{
    public int WeaponNUM;
    public int WCategoryNUM;
    public float damge;
    public string WeaponName;
    public float MDurability;
    public float NowDurability;
}

public class PlayerAttack : MonoBehaviour
{


    public int WNUM;



    public List<WeaponeList> weaponeList = new List<WeaponeList>();

    string WeaponIMAGE = "WeaponItem/";
    public Sprite InImage;
    //private Combo cb;
    private WeaponCategory WCategory;


    public GameObject CountOBJ;
    public WeaponCount Count;
    public WColorChange WColor;

    public Image WpImage;
    public Image FrontWpImage;

    GameManager myChar;

    public Animator anim;
    public Animator WeaponAnim;
    private WeaponSound weaponSound;
    private PlayerMove playerMove;


    public List<EnemySpec> EnemyList = new List<EnemySpec>();

    private void Start()
    {
        myChar = GameManager.myChar;
        //cb = this.GetComponent<Combo>();
        WCategory = this.GetComponent<WeaponCategory>();
        playerMove = this.GetComponent<PlayerMove>();
        anim = this.GetComponent<Animator>();
        weaponSound = WeaponAnim.GetComponent<WeaponSound>();
    }
    void Update()
    {
        if (!myChar.PDonMove && !playerMove.inSky )
        {
                if (Input.GetMouseButtonDown(0) && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack2") || Input.GetMouseButtonDown(0) && !anim.GetCurrentAnimatorStateInfo(0).IsName("HeavyAttack"))
                {

                    if (EnemyList.Count != 0)
                    {
                        //cb.ComboUP();
                        if (weaponeList[WNUM].MDurability != 0)
                        {
                            FrontWpImage.fillAmount -= weaponeList[WNUM].MDurability;
                            weaponeList[WNUM].NowDurability = FrontWpImage.fillAmount;
                        }
                    }
                    WeaponAnim.SetTrigger("ATTACK");
                    anim.SetTrigger("ATTACK");
                } 
        }
        if(FrontWpImage.fillAmount <= 0)
        {
            weaponeList.RemoveAt(WNUM);
            WNUM--;
            ActiveWeapone(WNUM);
            Count.DestroyList(WNUM);          
        }
        WeaponeChange();
    }
    private void WeaponeChange()
    {
        if (weaponeList.Count > 1)
        {
            float wheelInput = Input.GetAxis("Mouse ScrollWheel");

            if (wheelInput > 0) //위로 스크롤
            {
                if(weaponeList.Count - 1 == WNUM)
                {
                    WNUM = 0;
                }
                else
                {
                    WNUM++;
                }
            }
            if(wheelInput < 0) //아래로 스크롤
            {
                if(0 == WNUM)
                {
                    WNUM = weaponeList.Count - 1;
                }
                else
                {
                    WNUM--;
                }
            }
            WColor.ColorChangeStart();
            ActiveWeapone(WNUM);
        }
    }

    public void AttackStart()
    {
        for (int i = 0; i < EnemyList.Count; i++)
        {
            if (this.transform.position.x > EnemyList[i].gameObject.transform.position.x)
            {
                EnemyList[i].Knockback(false);
            }
            else
            {
                EnemyList[i].Knockback(true);
            }
            EnemyList[i].anim.SetTrigger("Hit");
            EnemyList[i].EHP -= weaponeList[WNUM].damge;
        }
    }


    public void ActiveWeapone(int num)
    {
        //초기화
        WeaponIMAGE = "WeaponItem/";

        //UI수치 대입
        FrontWpImage.fillAmount = weaponeList[num].NowDurability;


        //리소스 불러오기 및 적용
        weaponSound.ScoundSetting(weaponeList[num].WeaponNUM);
        WeaponAnim.SetFloat("Blend", weaponeList[num].WeaponNUM);
        anim.SetInteger("WEAPONTYPE", weaponeList[WNUM].WCategoryNUM);
        WeaponAnim.SetInteger("WEAPONTYPE", weaponeList[WNUM].WCategoryNUM);
        WeaponIMAGE += weaponeList[num].WeaponName;
        InImage = Resources.Load<Sprite>(WeaponIMAGE);
        WpImage.GetComponent<RectTransform>().sizeDelta = new Vector2(InImage.texture.width, InImage.texture.height);
        FrontWpImage.GetComponent<RectTransform>().sizeDelta = new Vector2(InImage.texture.width, InImage.texture.height);
        WpImage.sprite = InImage;
        FrontWpImage.sprite = InImage;
    }
    public void pickWeapon(int WeaPoneNUM, int ItemCategory, float Damge, string Name, float durability ,float NowDurability)
    {
        //LIST에 추가
        weaponeList.Add(new WeaponeList());
        WNUM = weaponeList.Count - 1;
        Count.PLUS();

        //초기화
        WeaponIMAGE = "WeaponItem/";

        //무기 데이터 대입
        weaponeList[WNUM].WeaponNUM = WeaPoneNUM;
        weaponeList[WNUM].WCategoryNUM = ItemCategory;
        weaponeList[WNUM].damge = Damge;
        weaponeList[WNUM].WeaponName = Name;
        if(durability == 0) //0일시 그냥 계산하는 경우 무한이 떠버림
        {
            weaponeList[WNUM].MDurability = 0;
        }
        else
        {
            weaponeList[WNUM].MDurability = 1 / durability;
        }
        weaponeList[WNUM].NowDurability = NowDurability;

        //UI수치 대입
        FrontWpImage.fillAmount = weaponeList[WNUM].NowDurability;
        anim.SetInteger("WEAPONTYPE", weaponeList[WNUM].WCategoryNUM);
        WeaponAnim.SetInteger("WEAPONTYPE", weaponeList[WNUM].WCategoryNUM);

        //리소스 불러오기 및 적용
        WeaponIMAGE += weaponeList[WNUM].WeaponName;
        InImage = Resources.Load<Sprite>(WeaponIMAGE);
        WpImage.GetComponent<RectTransform>().sizeDelta = new Vector2(InImage.texture.width, InImage.texture.height);
        FrontWpImage.GetComponent<RectTransform>().sizeDelta = new Vector2(InImage.texture.width, InImage.texture.height);
        WpImage.sprite = InImage;
        FrontWpImage.sprite = InImage;
    }
}


