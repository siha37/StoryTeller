using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WSound
{
    [System.Serializable]
    public class SoundClip
    {
        public AudioClip WeaponClip;
        public List<int> Numbering = new List<int>();
    }
}
public class WeaponSound : MonoBehaviour
{
    AudioSource thisAudio;
    public List<WSound.SoundClip> SoundClips = new List<WSound.SoundClip>();

    private void Start()
    {
        thisAudio = GetComponent<AudioSource>();
    }
    public int ScoundSetting(int NUM)
    {
        for(int i=0;i<SoundClips.Count;i++)
        {
            if(SoundClips[i].Numbering.Count == 1)
            {
                if(SoundClips[i].Numbering[0] == NUM)
                {
                    thisAudio.clip = SoundClips[i].WeaponClip;
                    return 0;
                }
            }
            else 
            {
                for (int j = 0; j < SoundClips[i].Numbering.Count; j++)
                {
                    if (SoundClips[i].Numbering[j] == NUM)
                    {
                        thisAudio.clip = SoundClips[i].WeaponClip;
                        return 0;
                    }
                }
            }
        }
        return 0;
    }

    public void SoundPlay()
    {
        thisAudio.Play();
    }
}
