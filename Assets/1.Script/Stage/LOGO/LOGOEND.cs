using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LOGOEND : MonoBehaviour
{
    AudioSource audio;
    private void Start()
    {
        audio = this.GetComponent<AudioSource>();
    }
    public void ENDLOGO()
    {
        SceneManager.LoadScene("Start");
    }
    public void AudioStart()
    {
        audio.Play();
    }
}
