using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UPTentacle : MonoBehaviour
{
    private Transform Playertf;
    private BoxCollider2D BoxCol;
    private float Rx, Lx;
    private Vector3 PPos;

    public GameObject TentacleMark;
    public GameObject RealTentacle;
    public float WaitTime;
    public int Count;
    public List<Vector3> TentaclePos = new List<Vector3>();
    public List<GameObject> RTentacle = new List<GameObject>();

    [Header("RayCast")]
    public float RayDistace =0;

    /*
    private void Start()
    {
        BoxCol = GetComponent<BoxCollider2D>();
        Rx = this.transform.position.x + (BoxCol.size.x/2);
        Lx = this.transform.position.x - (BoxCol.size.x / 2);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            Playertf = col.transform;
        }
    }

    private void Update()
    {
        Debug.DrawRay(new Vector3(PPos.x, PPos.y, 0), transform.up * -1 * RayDistace, Color.red);
        if (Input.GetKeyDown(KeyCode.F))
        {
            UPStart();
        }
    }
    public void UPStart()
    {
        RaycastHit2D hit;
        TentaclePos.Clear();
        float radius1, radius2;//L,R
        PPos = Playertf.position;
        if(Playertf.position.x < Lx+2)
        {
            radius1 = PPos.x + 2;
            radius2 = PPos.x + 15;
        }
        else if(Playertf.position.x > Rx - 2)
        {
            radius1 = PPos.x - 15;
            radius2 = PPos.x - 2;
        }
        else
        {
            radius1 = PPos.x - 10;
            radius2 = PPos.x + 10;
        }
        hit = Physics2D.Raycast(new Vector3(PPos.x, PPos.y, 0), Vector3.down, RayDistace, LayerMask.GetMask("FLOOR"));
        if (hit)
        {
            TentaclePos.Add(hit.point);
        }
        for (int i=0;i<Count;i++)
        {
            bool Chack = true;
            float num = Random.Range(radius1, radius2);
            for(int j=0;j<TentaclePos.Count -1;j++)
            {
                if (TentaclePos[j].x + 2 > num && TentaclePos[j].x - 2 < num)
                {
                    Chack = false;
                    break;
                }
            }
            if(!Chack)
            {
                i--;
                continue;
            }
            hit = Physics2D.Raycast(new Vector3(num, PPos.y, 0), Vector3.down , RayDistace,LayerMask.GetMask("FLOOR"));
            if(hit)
            {
                TentaclePos.Add(hit.point);
            }
            else
            {
                Debug.LogError("현재 RayCast 감지가 제대로 이루워지지 않습니다.");
            }
        }
        StartCoroutine(CreatTentacle());
    }


    IEnumerator CreatTentacle()
    {
        for (int i=0;i<=Count;i++)
        {
            RTentacle.Add(Instantiate(TentacleMark, TentaclePos[i], TentacleMark.transform.rotation, this.transform));
            Debug.Log("Position" + RTentacle[i].transform.position + "Local" + RTentacle[i].transform.localPosition);
        }
        yield return new WaitForSeconds(WaitTime);

        for (int i = 0; i <= Count; i++)
        {
           Instantiate(RealTentacle, RTentacle[i].transform.position - new Vector3(0f,5.3f,0f), TentacleMark.transform.rotation, this.transform);
        }
        for (int i = 0; i < RTentacle.Count; i++)
        {
            Destroy(RTentacle[i].gameObject);
        }
        RTentacle.Clear();
    }
    */


    private void Start()
    {
        BoxCol = GetComponent<BoxCollider2D>();
         // col bound 데이터 인풋
        Rx = this.transform.position.x+BoxCol.offset.x + (BoxCol.size.x / 2); //Col에서 가장 오른쪽
        Lx = this.transform.position.x + BoxCol.offset.x - (BoxCol.size.x / 2); //Col에서 가장 왼쪽
    }


    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag =="Player")
        {
            Playertf = col.transform;
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if(col.tag =="Player")
        {
            Debug.Log("Player감지가 불가능 합니다.촉수 패턴을 중단 합니다.");
            Playertf = null;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            UPStart();
        }
    }

    public void UPStart()
    {
        if (Playertf != null)
        {
            PPos = Playertf.position; //글로벌 포지션
            /*
             1.플레이어 x축 감지 - RayCast단독 사용 y 추출 - TentaclePos의 위치값 삽입 ** 주의 카운트 기본 사용은 플레이어 위치 촉수는 포함 안했음
             2.각 주의  count 값에 맞게 위치 값 출력 - Rx Lx 사용 Clamp 함수 사용 필요 
             3.LocalPos 값과의 차이 주의 *특히 RealTentacle이 가장 문제가 큼
            */
            TentaclePos.Clear();
            float radius1, radius2;//L,R
            PPos = Playertf.position;
            if (Playertf.position.x < Lx + 2)
            {
                radius1 = PPos.x + 2;
                radius2 = PPos.x + 15;
            }
            else if (Playertf.position.x > Rx - 2)
            {
                radius1 = PPos.x - 15;
                radius2 = PPos.x - 2;
            }
            else
            {
                radius1 = PPos.x - 10;
                radius2 = PPos.x + 10;
            }
            RaycastHit2D hit;

            for (int i = 0; i < Count; i++)
            {
                if (i == 0)
                {
                    hit = Physics2D.Raycast(PPos, Playertf.up * -1, RayDistace, LayerMask.GetMask("FLOOR"));
                    if (hit)
                    {
                        TentaclePos.Add(hit.point);
                    }
                    continue;
                }
                //Random  섞 시작
                bool Chack = true;
                float NowRandomX = Random.Range(radius1, radius2);
                for (int j = 0; j < TentaclePos.Count - 1; j++)
                {
                    if (TentaclePos[j].x + 2 > NowRandomX && TentaclePos[j].x - 2 < NowRandomX)
                    {
                        Chack = false;
                        break;
                    }
                }
                if (!Chack)
                {
                    i--;
                    continue;
                }
                hit = Physics2D.Raycast(new Vector3(NowRandomX, PPos.y, 0), Playertf.up * -1, RayDistace, LayerMask.GetMask("FLOOR"));
                if (hit)
                {
                    TentaclePos.Add(hit.point);
                }

            }
            StartCoroutine(CreatTentacle());
        }
    }


    IEnumerator CreatTentacle()
    {
        for(int i=0;i< Count;i++)
        {
            RTentacle.Add(Instantiate(TentacleMark,TentaclePos[i],TentacleMark.transform.rotation));
        }
        yield return new WaitForSeconds(WaitTime);

        for (int i = 0; i < Count; i++)
        {
            Instantiate(RealTentacle, TentaclePos[i]-new Vector3(0,5.34f,0) ,RealTentacle.transform.rotation);
        }

        for (int i = 0; i < RTentacle.Count; i++)
        {
            Destroy(RTentacle[i]);
        }
        RTentacle.Clear();

    }
}
