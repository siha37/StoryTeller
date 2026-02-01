using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpec : MonoBehaviour
{
    //변수
    public float EHP = 20f;
    public int ESpeed;
    private bool DIEEffect_Runing = false;
    public float KnockbackDistance;

    //this 컴포지션
    private Transform tf;
    private Material DissolveEffect;
    public SpriteRenderer spriteRenderer;
    private AudioSource thisAudio;

    //스크립트
    private EnemyAI EnemyAI;
    private EnemyHitChack EnemyHit;

    private DorajiAI DorajiAI;

    private AnemoneAI AnemoneAI;

    public Animator anim;


    //GameManager
    GameManager myChar;

    private void Start()
    {
        myChar = GameManager.myChar;
           thisAudio = this.GetComponent<AudioSource>();
           anim = this.GetComponent<Animator>();
        tf = this.transform;
        EnemyHit = this.GetComponent<EnemyHitChack>();
        if (this.GetComponent<EnemyAI>() != null)
        {
            EnemyAI = this.GetComponent<EnemyAI>();
        }
        else if(this.GetComponent<DorajiAI>() != null)
        {
            DorajiAI = this.GetComponent<DorajiAI>();
        }
        else if(this.GetComponent<AnemoneAI>() != null)
        {
            AnemoneAI = this.GetComponent<AnemoneAI>();
        }
        DissolveEffect = Instantiate(spriteRenderer.material);
        DissolveEffect.SetInt("_PixelateOnOff", 1);
    }

    private void Update()
    {
        if(EHP <= 0f)
        {
            EnemyHit.DelList();
            if(!DIEEffect_Runing)
            {
                if (EnemyAI != null)
                {
                    EnemyAI.EnemyStop(0);
                }
                else if(DorajiAI != null)
                {
                    DorajiAI.EnemyStop(0);
                }
                else
                {
                    AnemoneAI.EnemyStop(0);
                }
                StartCoroutine(DIEEffect());
            }
        }
    }
    IEnumerator DIEEffect()
    {
        myChar.EnemyScore++;
        for (float i=1.3f;i >= -0.5f;i-=0.05f)
        {
            DIEEffect_Runing = true;
            yield return new WaitForSeconds(0.005f);
            DissolveEffect.SetFloat("_PixelDissolveAmount", i);
            spriteRenderer.sharedMaterial = DissolveEffect;
        }
        Destroy(this.gameObject);
        DIEEffect_Runing = false;
    }
    public void Knockback(bool RL)
    {
        thisAudio.Play();
        float Plus = KnockbackDistance;
        if (!RL)
        {
            Plus *= -1f;
        }
        Vector3 backPosition = new Vector3(tf.position.x + Plus, tf.position.y, tf.position.z);
        float time = 1.5f;
        if (EnemyAI != null)
        {
            EnemyAI.EnemyStop(time);
        }
        else if(DorajiAI != null)
        {
            DorajiAI.EnemyStop(time);
        }
        else
        {
            AnemoneAI.EnemyStop(time);
        }
        StartCoroutine(KnockbackTime(backPosition)); 
    }
    IEnumerator KnockbackTime(Vector3 backPosition)
    {
        Vector3 NowPosition = tf.position;
        for(float i=0;i<1;i+=0.1f)
        {
            yield return new WaitForSeconds(0.003f);
            tf.position = Vector3.Lerp(NowPosition, backPosition,i);
        }
    }
}
