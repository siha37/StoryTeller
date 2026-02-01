using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropObjPeople : MonoBehaviour
{
    public IEnumerator AnimOff(Animator People)
    {
        Debug.Log("cha");
        yield return new WaitForSeconds(1.5f);
        People.SetBool("STORYING", false);
    }
}
