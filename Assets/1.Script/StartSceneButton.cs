using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneButton : MonoBehaviour
{
    GameManager myChar;

    private void Awake()
    {
        Screen.SetResolution(1920, 1080, true);
    }
    private void Start()
    {
        myChar = GameManager.myChar;
    }
    public void DownButton(string SceneName)
    {
        myChar.BeforeSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(SceneName);
    }
    public void NewStart()
    {
        myChar.InoutSceneData();
        myChar.SelectDayNum = 0;
    }
    public void QuitGameButton()
    {
        Application.Quit();
    }

    public void BackScene()
    {
        if(myChar.BeforeSceneName != null)
        {
            SceneManager.LoadScene(myChar.BeforeSceneName);
        }
    }
}
