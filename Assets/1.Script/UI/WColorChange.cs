using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WColorChange : MonoBehaviour
{
    private WeaponCount WCount;
    private PlayerAttack playerA;
    public Color SeletColor;
    public Image NOWImage;
    int WNUM;
    private void Awake()
    {
        WCount = this.GetComponent<WeaponCount>();
        playerA = FindObjectOfType<PlayerAttack>();
    }
    public void StartBilud()
    {
        WNUM = 0;
        NOWImage = WCount.NowCount[WNUM].GetComponent<Image>();
        NOWImage.color = SeletColor;
    }
    public void ColorChangeStart()
    {
        if (WNUM != playerA.WNUM)
        {
            WNUM = playerA.WNUM;
            NOWImage.color = new Color(1, 1, 1);
            NOWImage = WCount.NowCount[WNUM].GetComponent<Image>();
            NOWImage.color = SeletColor;
        }
    }
}
