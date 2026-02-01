using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerLight : MonoBehaviour
{
    private StageManager StageManager;
    private UnityEngine.Experimental.Rendering.Universal.Light2D GlobalLight;
    private UnityEngine.Experimental.Rendering.Universal.Light2D thisLight;
    private void Start()
    {
        if (GameObject.FindObjectOfType<StageManager>())
        {
            StageManager = GameObject.FindObjectOfType<StageManager>();
        }
        thisLight = this.GetComponent<UnityEngine.Experimental.Rendering.Universal.Light2D>();
        FindLight();
    }
    public void FindLight()
    {
        if(GameObject.FindGameObjectWithTag("GLOBALLIGHT"))
        {
            GlobalLight = GameObject.FindGameObjectWithTag("GLOBALLIGHT").GetComponent<UnityEngine.Experimental.Rendering.Universal.Light2D>();
            ResetLight();
        }
        else
        {
            Debug.LogError("현재 클로벌라이트 테그가 달린 라이트가 없습니다");
        }
    }
    public void ResetLight()
    {
        if(thisLight == null)
        {
            thisLight = this.GetComponent<UnityEngine.Experimental.Rendering.Universal.Light2D>();
        }
        if(GlobalLight.color != Color.white && StageManager != null && StageManager.PlayerLightOnOff)
        {
            thisLight.enabled = true;
        }
        else
        {
            thisLight.enabled = false;
        }
    }

}
