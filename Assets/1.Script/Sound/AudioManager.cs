using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AudioClips
{
    public enum Type
    {
        NONE,
        GROUNDBASICESTAGE,
        SEABASICSTAGE,
        TIGERSTAGE,
        SEAKINGSTAGE
    }
}

public class AudioManager : MonoBehaviour
{
    public AudioClips.Type type;
    private StageManager stageManager =null;
    private AudioSource AudioSource ;
    public List<AudioClip> AudioClip = new List<AudioClip>();
    GameManager myChar;
    private void Start()
    {
        AudioSource = this.GetComponent<AudioSource>();
        myChar = GameManager.myChar;
        myChar.audioManager = this.gameObject.GetComponent<AudioManager>();
        if (GameObject.FindObjectOfType<StageManager>() != null)
        {
            stageManager = GameObject.FindObjectOfType<StageManager>();
            type = stageManager.Audiotype;
        }
        else
        {
            type = AudioClips.Type.NONE;
        }
        if (AudioSource.clip == null)
        {
            AudioSource.clip = AudioClip[0];
            AudioSource.Play();
        }
        AudioStart();
    }
    private void Update()
    {
        if(myChar.audioManager == null)
        {
            myChar.audioManager = this.gameObject.GetComponent<AudioManager>();
        }
        if (stageManager == null &&GameObject.FindObjectOfType<StageManager>() != null)
        {
            stageManager = GameObject.FindObjectOfType<StageManager>();
            type = stageManager.Audiotype;
            AudioStart();
        }
    }
    public void AudioChack()
    {
        Debug.Log("ChackComplte");
        if (GameObject.FindObjectOfType<StageManager>() != null)
        {
            stageManager = GameObject.FindObjectOfType<StageManager>();
            type = stageManager.Audiotype;
        }
        else
        {
            type = AudioClips.Type.NONE;
        }
        if (type != AudioClips.Type.NONE)
        {
            type = stageManager.Audiotype;
            AudioStart();
        }
    }
    public void AudioStart()
    {
        if (type != AudioClips.Type.NONE)
        {
            AudioSource.clip = AudioClip[((int)type)-1];
            AudioSource.Play();
        }
        else
        {
            AudioSource.clip = null;
        }
    }
}
