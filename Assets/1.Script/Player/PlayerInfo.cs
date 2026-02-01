using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerInfo : MonoBehaviour
{
    public float PlayerHp = 100;

    public Image HpBar;
    public GameObject GameOverCanvas;
    Rigidbody2D rd;
    GameManager myChar;
    public float KnockBackPower;
    public bool invincible;
    public float invincibleTime;
    public HPChange hPChange;
    PlayerMove playermove;

    [Header("Post Prosessing")]
    public Volume CameraVolume;
    VolumeProfile volumeProfile;
    Vignette vignette;
    private void Awake()
    {
        myChar = GameManager.myChar;
    }
    void Start()
    {
        rd = this.GetComponent<Rigidbody2D>();
        hPChange.HP_Percent(PlayerHp);
        playermove = this.GetComponent<PlayerMove>();
        CameraVolume = Camera.main.GetComponent<Volume>();
        volumeProfile = CameraVolume.profile;
    }


    void Update()
    {
        hPChange.HP_Percent(PlayerHp);
        if (PlayerHp <= 0)
        {
            GameOverCanvas.SetActive(true);
            StartCoroutine(Run_invincible(invincibleTime));
            AbleMove(0);
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            PlayerHp += 20;
        }
    }
    public void Damage(float damge)
    {
        if (!invincible)
        {
            StartCoroutine(hPChange.ColorEffect());
            if (volumeProfile != null)
            {
                StopCoroutine(DillFillter());
                volumeProfile.TryGet(out vignette);
                vignette.intensity.value = 0.4f;
                StartCoroutine(DillFillter());
            }
            PlayerHp -= damge;
            float Power;
            if (transform.eulerAngles.y == 0)
            {
                Power = KnockBackPower * -1;
            }
            else
            {
                Power = KnockBackPower;
            }
            rd.AddForce(new Vector3(Power, KnockBackPower, 0), ForceMode2D.Force);
            StartCoroutine(Run_invincible(invincibleTime));
            AbleMove(0.5f);
        }
    }
    public void Damage(float damge,float KnockBackPower)
    {
        if (!invincible)
        {
            StartCoroutine(hPChange.ColorEffect());
            if (volumeProfile != null)
            {
                StopCoroutine(DillFillter());
                volumeProfile.TryGet(out vignette);
                vignette.intensity.value = 0.4f;
                StartCoroutine(DillFillter());
            }
            PlayerHp -= damge;
            float Power;
            if (transform.eulerAngles.y == 0)
            {
                Power = KnockBackPower * -1;
            }
            else
            {
                Power = KnockBackPower;
            }
            rd.AddForce(new Vector3(Power, KnockBackPower, 0), ForceMode2D.Force);
            StartCoroutine(Run_invincible(invincibleTime));
            AbleMove(0.5f);
        }
    }

    public void NoKnockBackDamage(float damge)
    {
        if (volumeProfile != null)
        {
            StopCoroutine(DillFillter());
            volumeProfile.TryGet(out vignette);
            vignette.intensity.value = 0.4f;
            StartCoroutine(DillFillter());
        }
        PlayerHp -= damge;
    }
    public void RKnockBackDamage(float damge, float KnockBackPower)
    {
        NoKnockBackDamage(damge);
        rd.AddForce(new Vector3(KnockBackPower, KnockBackPower, 0), ForceMode2D.Force);
    }
    IEnumerator DillFillter()
    {
        for (float i = 0.4f; i > 0; i -= 0.005f)
        {
            yield return new WaitForSeconds(0.02f);
            vignette.intensity.value = i;
        }
    }
    public void Hill(float Percent)
    {
        PlayerHp += 100 * Percent / 100;
        if (PlayerHp > 100)
        {
            PlayerHp = 100;
        }
    }
    public void AbleMove(float Time)
    {
        myChar.PDonMove = true;
        if (Time != 0)
        {
            StartCoroutine(AbleMoveDelay(Time));
        }
    }
    public void TrunMoveOff()
    {
        StopCoroutine(playermove.TrunMove());
        playermove.isPlatform = true;
    }
    public void Off_AbleMove()
    {
        myChar.PDonMove = false;
    }
    IEnumerator AbleMoveDelay(float Time)
    {
        yield return new WaitForSeconds(Time);
        myChar.PDonMove = false;
    }
    public void Run_invincible()
    {
        invincible = true;
    }
    public void Off_invincible()
    {
        invincible = false;
    }
    IEnumerator Run_invincible(float time)
    {
        invincible = true;
        yield return new WaitForSeconds(time);
        invincible = false;
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        if(col.collider.tag == "Player")
        {
            Debug.Log(col.collider.tag);
        }
    }
}
