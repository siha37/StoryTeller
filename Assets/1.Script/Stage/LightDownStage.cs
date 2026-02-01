using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightDownStage : MonoBehaviour
{
    GameManager myChar;
    private UnityEngine.Experimental.Rendering.Universal.Light2D MyLight;
    private void Start()
    {
        myChar = GameManager.myChar;
        MyLight = this.GetComponent<UnityEngine.Experimental.Rendering.Universal.Light2D>();
        if(!myChar.DAYORNIGHT)
        {
            Color Black = new Color(0.18f, 0.18f, 0.18f);
            MyLight.color = Black;
        }
    }

}
