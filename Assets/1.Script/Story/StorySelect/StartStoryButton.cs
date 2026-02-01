using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartStoryButton : MonoBehaviour
{
    public Toggle[] StoryToggles;
    GameManager myChar;


    private int NowNUM =0;
    private bool ListChack = true;

    private void Start()
    {
        myChar = GameManager.myChar;
    }

    void Update()
    {
        if(!ListChack)
        {
            for (int i = 0; i < StoryToggles.Length; i++)
            {
                if (i== NowNUM)
                {
                    continue;
                }
                StoryToggles[i].interactable = false;
            }
        }
    }

    public void DontToggle(int NUM)
    {
        if(ListChack)
        {
            NowNUM = NUM-1;
            ListChack = false;
        }
        else
        {
            for (int i = 0; i < StoryToggles.Length; i++)
            {
                StoryToggles[i].interactable = true;
            }
            ListChack = true;
        }
    }
    public void MainSceneMove()
    {
        SceneManager.LoadScene(StoryToggles[NowNUM].gameObject.name);
    }
}
