using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingNext : MonoBehaviour
{
    public bool Nextalbe =false;
    private void Start()
    {
        StartCoroutine(ABLE());
    }
    void Update()
    {
        if(Nextalbe)
        {
            if (Input.anyKeyDown)
            {
                SceneManager.LoadScene("NIGHTStage");
            }
        }
    }

    IEnumerator ABLE()
    {
        yield return new WaitForSeconds(2f);
        Nextalbe = true;
    }
}
