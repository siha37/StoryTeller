using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum RaL
{
    Right,
    Left
}

public class MapRunMode : MonoBehaviour
{
    public bool RunMapAble;
    Transform tf;
    public RaL Ral;
    public float Runspeed;

    private PlayerMove Player;

    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMove>(); 
        tf = this.transform;
    }


    private void Update()
    {
        if (RaL.Right == Ral)
        {
            Runspeed *= 1;
        }
        else
        {
            if (Runspeed > 0)
            {
                Runspeed *= -1;
            }
        }
        if (RunMapAble)
        {
            tf.Translate(new Vector3(Runspeed, 0, 0) * Time.deltaTime);
        }
    }


    public IEnumerator SpeedDown()
    {
        float BasicSpeed = Runspeed;
        for(int i=0;i< 100;i++)
        {
            yield return new WaitForSeconds(0.01f);
            Runspeed = BasicSpeed * (100 - i) / 100;
            Player.PlatformReset();
        }
    }
}
