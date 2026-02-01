using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class King_of_Sea_Ctrl : MonoBehaviour
{
    public float Tentacle_UP_Time_Min, Tentacle_UP_Time_Max;
    public float WaitDelay_Time_Min, WaitDelay_Time_Max;

    [Header("OBJ")]
    public UPTentacle UPTentacle;
    private SkeletonAnimation skeleton;
    public SharkControll Shark;
    public StageManager StageManager;

    [Header("AttackControll")]
    public bool UPTENTACLE;
    public bool SHARK;
    public int TotalCount;
    private int Count;

    private void Start()
    {
        skeleton = this.GetComponent<SkeletonAnimation>();
        StartCoroutine(FightBoss());
    }

    IEnumerator FightBoss()
    {
        float time = Random.Range(WaitDelay_Time_Min, WaitDelay_Time_Max);
        yield return new WaitForSeconds(time);
        for (int i=0;i < 3;i++)
        {
            float Ttime = Random.Range(Tentacle_UP_Time_Min, Tentacle_UP_Time_Max);
            yield return new WaitForSeconds(Ttime);
            Tentacle();
        }
        time = Random.Range(WaitDelay_Time_Min, WaitDelay_Time_Max);
        yield return new WaitForSeconds(time);
        StartCoroutine(SharkSpon());
        yield return new WaitForSeconds(3f);
        StartCoroutine(FightBoss());
    }
    void Tentacle()
    {
        skeleton.AnimationState.SetAnimation(0, "attack", false);
        skeleton.AnimationState.AddAnimation(0, "idle", true,0f);
        UPTentacle.UPStart();
    }
    IEnumerator SharkSpon()
    {
        skeleton.AnimationState.SetAnimation(0, "attack_2", false);
        skeleton.AnimationState.AddAnimation(0, "idle", true, 0f);
        yield return new WaitForSeconds(0.1f);
        Shark.RunShark();
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.tag =="Player")
        {
            col.gameObject.GetComponent<PlayerInfo>().RKnockBackDamage(5,400);
        }
    }
}
