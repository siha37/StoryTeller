using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeopleScore : MonoBehaviour
{
    GameManager myChar;
    Animator anim;
    private int ActiveAnimHash;
    private bool SettingComplteScore;
    private void Start()
    {
        myChar = GameManager.myChar;
        anim = this.GetComponent<Animator>();
    }
    public void ScoreUp(int num)
    {
        if(!SettingComplteScore)
        {
            SettingComplteScore = true;
            myChar.ScoreInPut(3, num);
            myChar.TotalReset();
        }
    }
    public void ScoreDown(int num)
    {
        if (!SettingComplteScore)
        {
            SettingComplteScore = true;
            myChar.ScoreInPut(2, num);
            myChar.TotalReset();
        }
    }
    public void StateReset()
    {
        SettingComplteScore = false;
    }
}
