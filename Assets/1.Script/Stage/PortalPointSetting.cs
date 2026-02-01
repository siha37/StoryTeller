using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class SceneNameList
{
    public string[] SceneBasicName = new string[4];
    public List<int> SceneCount = new List<int>();
}


public class PortalPointSetting : MonoBehaviour
{
    public SceneNameList sceneNameList;
    public GameManager myChar;
    public string SceneName;
    public bool PlayerChack = false;
    private TextMeshPro ELabel;

    private void Start()
    {
        myChar = GameManager.myChar;
        ELabel = this.transform.GetChild(0).GetComponent<TextMeshPro>();
        ELabel.gameObject.SetActive(false);
    }
    public string SceneNameInput(int num, int ConfirmationNUM)
    {
        if (ConfirmationNUM == 0)
        {
            if (sceneNameList.SceneCount[num] != 0)
            {
                int RandomNUM = Random.Range(0, sceneNameList.SceneCount[num]) + 1;
                SceneName = sceneNameList.SceneBasicName[num] + RandomNUM.ToString();
            }
            else
            {
                SceneName = sceneNameList.SceneBasicName[num];
            } 
        }
        else
        {
            SceneName = sceneNameList.SceneBasicName[num] + ConfirmationNUM.ToString();
        }
        return SceneName;
    }
    private void Update()
    {
        if(PlayerChack && Input.GetKeyDown(KeyCode.E))
        {
            myChar.ScoreInPut(0,100);
            StartCoroutine(myChar.SceneMove(SceneName));
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            ELabel.gameObject.SetActive(true);
            PlayerChack = true;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            ELabel.gameObject.SetActive(false);
            PlayerChack = false;
        }
    }
}
