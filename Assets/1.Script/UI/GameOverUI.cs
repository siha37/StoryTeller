using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public string SceneName;

    private bool EndChack = false;
    private bool DeilyChack = false;


    private GameObject GameOverCanvas;
    public SpriteRenderer DissoloveGround;
    public Material mat;
    private DonDestoryManager destoryManager;
    // Start is called before the first frame update
    private void Awake()
    { 
        GameOverCanvas = this.gameObject;
        mat = Instantiate(DissoloveGround.material);
        //DissoloveGround.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.anyKeyDown && EndChack)
        {
            EndChack = false; 
            //DissoloveGround.gameObject.SetActive(true);
            StartCoroutine(EndAnim());
        }
        else if (!EndChack && !DeilyChack)
        {
            DeilyChack = true;
            StartCoroutine(EndDeily());
        }
    }
    IEnumerator EndDeily()
    {
        yield return new WaitForSeconds(1f);
        EndChack = true;
    }
    IEnumerator EndAnim()
    {
        destoryManager = GameObject.FindObjectOfType<DonDestoryManager>();
        for (float i = 1.3f; i > -1.5f; i -= 0.01f)
        {
            yield return new WaitForSeconds(0.001f);
            mat.SetFloat("_time", i);
            DissoloveGround.sharedMaterial = mat;
        }
        SceneManager.LoadScene(SceneName);
        destoryManager.AllDestory();
    }
}
