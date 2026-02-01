using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Transform tf;
    private Rigidbody2D rd;
    private Animator anim;


    [Header("MOVE")]
    public float MoveSpeed;
    public float MoveRayCastDistance;
    private bool RightMoveAble;
    private bool LeftMoveAble;

    [Header("JUMP")]
    public float JumpSpeed;
    private bool Jumping = false;
    private bool UPJump = false;
    private float jumpTimeLimit = 0.2f;
    public float RayCastDownPosition;
    public float RayCastUpPosition;
    public float JumpX;
    public float RayJumpY;
    public bool inSky = false;
    public Collision2D col;

    [Header("TRUN")]
    [HideInInspector]
    public bool is_Trunnig =true;
    public float TrunUpChackDistance;
    public float TrunDistance;

    [Header("DownJunp")]
    private GameObject DownJumpTile;

    [HideInInspector]
    public bool isPlatform= false;
    public float PlatformSpeed;
    private float BeforeRY;
    GameManager myChar;
    private MapRunMode RunMap;
    float h;
    float v;

    private float Test =0;

    private void Start()
    {
        myChar = GameManager.myChar;
          rd = this.GetComponent<Rigidbody2D>();
        anim = this.GetComponent<Animator>();
        tf = this.transform;
    }

    private void Update()
    {
        Debug.DrawRay(tf.position,tf.up*TrunUpChackDistance,Color.red);
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");
        Debug.DrawRay(tf.position, tf.right * Test, Color.green);
        if (!myChar.PDonMove)
        {
            if (v >= 0&& Input.GetButtonDown("Jump") && !Jumping)
            {
                StartCoroutine(Jump());
            }
            if(v < 0 && Input.GetButtonDown("Jump"))//다운점프
            {
                Debug.Log(v);
                DownJump();
            }
            if (isPlatform)
            {
                PlatformMove();
            }
            if(Input.GetButtonDown("Fire3"))
            {
                Trun();
            }
            if(is_Trunnig)
            {
                Move(h);
            }
            GroundChack();
        }
    }
    
    //점프
    private IEnumerator Jump()
    {
        float jumpTimer = 0;
        while (true)
        {
            inSky = true;
               Jumping = true;
            UPJump = true;
            yield return new WaitForEndOfFrame();

            if (jumpTimer == 0)//점프 시작 부분 (이펙트 사용시 또는 이외)
            {
                anim.SetBool("JUMPDOWN",false);
                anim.SetBool("JUMP", true);
            }

            if (!Input.GetButton("Jump") || jumpTimer >= jumpTimeLimit)
            {
                anim.SetBool("JUMPDOWN", true);
                UPJump = false;
                break;
            }

            rd.velocity = Vector2.zero;
            rd.AddForce(Vector2.up * JumpSpeed * ((jumpTimer * 10f) +3f), ForceMode2D.Impulse);
            jumpTimer += Time.deltaTime;
        }
    }
    //이동
    private void Move(float h)
    {
        RaycastHit2D hit;
        hit = Physics2D.Raycast(transform.position, transform.right, MoveRayCastDistance, LayerMask.GetMask("FLOOR"));


        Vector3 xTf = tf.position + new Vector3(JumpX, 0, 0);
        Vector3 xTf2 = tf.position + new Vector3(JumpX * -1, 0, 0);


        if (hit)
        {
            if(hit.transform.tag == "UNDERGROUND")
            {
                if (tf.eulerAngles.y == 0f)
                {
                    RightMoveAble = false;
                    LeftMoveAble = true;
                }
                else
                {
                    RightMoveAble = true;
                    LeftMoveAble = false;
                }
            }
        }
        else
        {
            RightMoveAble = true;
            LeftMoveAble = true;
        }
        if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Attack") && !anim.GetCurrentAnimatorStateInfo(0).IsName("Attack2"))
        {
            if (h < 0 && LeftMoveAble)
            {
                tf.rotation = Quaternion.Euler(0, 180, 0);
                tf.Translate(Time.deltaTime * MoveSpeed * Vector3.right);
                anim.SetBool("MOVE", true);
            }
            else if (h > 0 && RightMoveAble)
            {
                tf.rotation = Quaternion.Euler(0, 0, 0);
                tf.Translate(Time.deltaTime * MoveSpeed * Vector3.right);
                anim.SetBool("MOVE", true);
            }
            else
            {
                anim.SetBool("MOVE", false);
            }
        }
    }
    //구르기
    private void Trun()
    {
        if (is_Trunnig && !Jumping && !anim.GetBool("JUMPDOWN"))
        {
            is_Trunnig = false;
            anim.SetTrigger("TRUN");
            StartCoroutine(TrunMove());
        }
    }

    public IEnumerator TrunMove()
    {
        Vector3 NowPos = tf.position;
        float Distance = TrunDistance;
        float RayCastDistance = Distance +1.5f;
        if (h < 0)
        {
            tf.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if(h > 0)
        {
            tf.rotation = Quaternion.Euler(0, 0, 0);
        }
        if (tf.eulerAngles.y != 0f && Distance > 0)//left
        {
            Distance *= -1 ;
        }
        RaycastHit2D Trunhit;
        Trunhit = Physics2D.Raycast(NowPos, tf.right, RayCastDistance, LayerMask.GetMask("FLOOR"));
        float xClamp;
        if (Trunhit)
        {
            xClamp = Trunhit.point.x- NowPos.x;
            if (xClamp < 0)
            {
                xClamp += 0.3f;
            }
            else
            {
                xClamp -= 0.3f;
            }
        }
        else
        {
            xClamp = Distance;
        }
        Vector3 TargetPos = tf.position + new Vector3(Distance, 0,0);
        xClamp += tf.position.x;
        for (float i =0;i <= 1;i+=0.05f)
        {
            yield return new WaitForSeconds(0.014f);
            float x = Mathf.Lerp(NowPos.x,TargetPos.x,i);
            tf.position = new Vector3(x, tf.transform.position.y, tf.transform.position.z);
            if (NowPos.x>TargetPos.x && tf.position.x <xClamp || NowPos.x < TargetPos.x && tf.position.x > xClamp)
            {
                break;
            }
        }
        is_Trunnig = true;
    }


    //다운점프
    private void DownJump()
    {
        Debug.Log("DownJumpStart");
        if (DownJumpTile != null)
        {
            DownJumpTile.GetComponent<CompositeCollider2D>().isTrigger = true;
            DownJumpTile = null;
        }
    }


    //이동 맵 관련 
    public void PlatformMove()
    {
        if (BeforeRY != tf.eulerAngles.y) //MRight
        {
            PlatformSpeed *= -1;
        }
        BeforeRY = tf.eulerAngles.y;
        tf.Translate(new Vector3(PlatformSpeed, 0, 0) * Time.deltaTime);
    }
    public void PlatformReset()
    {
        if (RunMap != null && isPlatform)
        {
            PlatformSpeed = RunMap.Runspeed;
        }
    }


    // 지면 체크
    public void GroundChack()
    {
        Vector3 xTf = tf.position + new Vector3(JumpX, RayJumpY, 0);
        Vector3 xTf2 = tf.position + new Vector3(JumpX * -1, RayJumpY, 0);
        RaycastHit2D hit = Physics2D.Raycast(xTf, tf.up * -1, RayCastDownPosition, LayerMask.GetMask("FLOOR"));
        RaycastHit2D hit2 = Physics2D.Raycast(xTf2, tf.up * -1, RayCastDownPosition, LayerMask.GetMask("FLOOR")); 
        RaycastHit2D[] hit3 = Physics2D.RaycastAll(tf.position, tf.up, RayCastUpPosition, LayerMask.GetMask("FLOOR"));
        if (!UPJump)
        {
            if (hit)
            {
                if (hit.transform.tag == "UNDERGROUND" ||  hit.transform.tag == "DOWNUNDERGROUND" && !hit.transform.GetComponent<CompositeCollider2D>().isTrigger )
                {
                    inSky = false;
                    DownFalse();
                }
            }
            else if (hit2)
            {
                if (hit2.transform.tag == "UNDERGROUND" || hit2.transform.tag == "DOWNUNDERGROUND" && !hit2.transform.GetComponent<CompositeCollider2D>().isTrigger)
                {
                    inSky = false;
                    DownFalse();
                }
            } 
            else 
            {
                inSky = true;
                anim.SetBool("JUMPDOWN", true);
            }
        }
        else
        {
            for (int i = 0; i < hit3.Length; i++)
            {
                if (hit3[i])
                { 
                    if (hit3[i].transform.tag == "DOWNUNDERGROUND")
                    {
                        hit3[i].transform.GetComponent<CompositeCollider2D>().isTrigger = true;
                    }
                }
            }
        }
    }
    private void DownFalse()
    {
        if (anim.GetBool("JUMPDOWN"))
        {
            anim.SetBool("JUMPDOWN", false);
        }
        anim.SetBool("JUMP", false);
        Jumping = false;
    }
    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.tag == "Player")
        {
            Jumping = true;
            is_Trunnig = false;
        }
        if (col.gameObject.tag == "DOWNUNDERGROUND")
        {
            DownJumpTile = null;
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "UNDERGROUND" && col.gameObject.GetComponent<MapRunMode>() != null && !isPlatform && col.gameObject.GetComponent<MapRunMode>().RunMapAble || col.gameObject.tag == "DOWNUNDERGROUND" && col.gameObject.GetComponent<MapRunMode>() != null && !isPlatform && col.gameObject.GetComponent<MapRunMode>().RunMapAble)
        {
            isPlatform = true;
            RunMap = col.gameObject.GetComponent<MapRunMode>();
            PlatformSpeed = RunMap.Runspeed;
            BeforeRY = tf.eulerAngles.y;
        }
        if(col.gameObject.tag =="UNDERGROUND")
        {
            is_Trunnig = true;
        }
        if (col.gameObject.tag == "DOWNUNDERGROUND")
        {
            is_Trunnig = true;
            DownJumpTile = col.gameObject;
        }
    }
}
