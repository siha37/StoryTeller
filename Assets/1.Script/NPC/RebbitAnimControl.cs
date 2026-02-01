using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RebbitAnimControl : MonoBehaviour
{
    public Animator anim;
    public void Animset(int num)
    {
        anim.SetFloat("Blend", num);
    }
}
