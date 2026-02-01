using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace ParallaxBackGround
{
    [System.Serializable]
    public class OBJ
    {
        public float speed;
        public List<Transform> obj = new List<Transform>();
    }
}

public class ParallaxScrolling : MonoBehaviour
{
    public MainCameraF Maincamera;
    public bool AbleY = false;


    [Header("SETTING")]
    public List<ParallaxBackGround.OBJ> BackGroundSeeting = new List<ParallaxBackGround.OBJ>();


    private void Update()
    {
        if(Maincamera == null)
        {
            Maincamera = Camera.main.GetComponent<MainCameraF>();
        }
        if(Maincamera.BackGroundPos.x != 0 || Maincamera.BackGroundPos.y != 0)
        {
            for(int i=0;i< BackGroundSeeting.Count;i++)
            {
                float x = BackGroundSeeting[i].speed * Maincamera.BackGroundPos.x;
                for(int j=0;j < BackGroundSeeting[i].obj.Count;j++)
                {
                    if(AbleY)
                    {
                        Vector3 TargetPos = new Vector3(x + BackGroundSeeting[i].obj[j].position.x, Maincamera.BackGroundPos.y + BackGroundSeeting[i].obj[j].position.y, BackGroundSeeting[i].obj[j].position.z);
                        BackGroundSeeting[i].obj[j].position = TargetPos;
                    }
                    else
                    {
                        Vector3 TargetPos = new Vector3(x + BackGroundSeeting[i].obj[j].position.x, BackGroundSeeting[i].obj[j].position.y, BackGroundSeeting[i].obj[j].position.z);
                        BackGroundSeeting[i].obj[j].position = TargetPos;
                    }
                }
            }
        }
    }
}
