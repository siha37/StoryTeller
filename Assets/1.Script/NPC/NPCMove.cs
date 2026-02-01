using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCMove : MonoBehaviour
{
    private Transform tf;
    public float RangeTime = 2f;
    public float UpDistance = 0.3f;
    Vector3 NowPosition;


    private void Start()
    {
        tf = this.transform;
        StartCoroutine(RandomMove());
        NowPosition = tf.position;
    }

    IEnumerator RandomMove()
    {
        float Rtime = Random.Range(0.1f, RangeTime);
        yield return new WaitForSeconds(Rtime);
        StartCoroutine(StartMoveUpDown());
    }
    IEnumerator StartMoveUpDown()
    {
        Vector3 FargetPosition = new Vector3(tf.position.x, tf.position.y+ UpDistance, tf.position.z);
        for(float i=0;i<= 1f;i+=0.1f)
        {
            yield return new WaitForSeconds(0.02f);
            tf.position = Vector3.Lerp(NowPosition,FargetPosition,i);
        }
        for (float i = 1; i >= 0f; i -= 0.1f)
        {
            yield return new WaitForSeconds(0.02f);
            tf.position = Vector3.Lerp(NowPosition, FargetPosition, i);
        }
        StartCoroutine(RandomMove());
    }
}
