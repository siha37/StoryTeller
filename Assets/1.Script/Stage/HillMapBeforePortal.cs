using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HillMapBeforePortal : MonoBehaviour
{
    GameManager myChar;
    public List<PortalSetting.PortalTypeList> PortalTypeList = new List<PortalSetting.PortalTypeList>();
    public List<int> ConfirmationNUM = new List<int>();


    private void Start()
    {
        myChar = GameManager.myChar;
    }
    public void SceneDataInput()
    {
        myChar = GameManager.myChar;
        myChar.PortalTypeList = PortalTypeList;
        myChar.ConfirmationNUM = ConfirmationNUM;
    }
}
