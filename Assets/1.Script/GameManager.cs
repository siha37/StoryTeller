using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    private static GameManager gamemanager = null;

    private void Awake()
    {
        if (gamemanager != null)
        {
            if (gamemanager != this)
            {
                Destroy(gameObject);
            }
        }
        SceneName = SceneManager.GetActiveScene().name; 
        PlayerChack();
    }
    public static GameManager myChar
    {
        get
        {
            if (gamemanager == null)
            {
                gamemanager = FindObjectOfType(typeof(GameManager)) as GameManager;
                if (gamemanager == null)
                {
                    GameObject obj = new GameObject("GameManager");
                    gamemanager = obj.AddComponent(typeof(GameManager)) as GameManager;
                    DontDestroyOnLoad(obj);
                }
            }
            return gamemanager;
        }
    }
    private string SceneName;
    private void Update()
    {
        if (SceneName != SceneManager.GetActiveScene().name)
        {
            SceneName = SceneManager.GetActiveScene().name;
            if(audioManager != null)
            {
                audioManager.AudioChack();
            }
            PlayerChack();
        }

    }
    //전 씬의 정보를 저장
    public string BeforeSceneName;
    //다음 씬에서 생성될 포탈의 데이터 저장
    public List<PortalSetting.PortalTypeList> PortalTypeList = new List<PortalSetting.PortalTypeList>();
    public List<int> ConfirmationNUM = new List<int>();

    //Peimary의 관한 변수
    public string OtherScene =null;
    public string OtherText = null;
    public int SelectDayNum;

    public void InoutSceneData()
    {
        OtherScene = null; 
        OtherText = null;
    }
    public void InoutSceneData(string Text,string SceneName)
    {
        OtherText = Text;
        OtherScene = SceneName;
    }

    //공격 관련
    public int MainComboNUM;
    public int MaxComboNUM;
    public int ComboClass;

    //플레이어 관련
    public bool PDonMove;
    void PlayerChack()
    {
        string SceneName = SceneManager.GetActiveScene().name;
        string[] NameStr = SceneName.Split(new char[] { '_' });
        if (NameStr[0] == "SimChog")
        {
            if (!GameObject.Find("PlayerPackages") && !GameObject.Find("PlayerPackages(Clone)"))
            {
                GameObject Player=Instantiate(Resources.Load("PREFEB/PlayerPackages") as GameObject);
                DontDestroyOnLoad(Player);
                DonDestoryManager DonDestorymanager = GameObject.FindObjectOfType<DonDestoryManager>();
                if (DonDestorymanager != null)
                {
                    DonDestorymanager.DonDestoryOgj.Add(Player);
                }
                if (GameObject.Find("PLAYERPOINT"))
                {
                    GameObject.FindGameObjectWithTag("Player").transform.position = GameObject.Find("PLAYERPOINT").transform.position;
                }
            }
            else
            {
                if(GameObject.Find("PLAYERPOINT"))
                {
                    GameObject.FindGameObjectWithTag("Player").transform.position = GameObject.Find("PLAYERPOINT").transform.position;
                }
            }
            StartCoroutine(BackDissolve());
        }
    }

    //스테이지 관련
    public bool DAYORNIGHT = true;
    SpriteRenderer sprite;

    //화면 전환
    public IEnumerator SceneMove(string SceneName)
    {
        sprite = Camera.main.transform.GetChild(0).GetComponent<SpriteRenderer>();
        Material DissolveEffect = Instantiate(sprite.material);
        DissolveEffect.SetFloat("_DissolveAmount", -0.1f);
        for (float i = -0.1f; i < 1.7; i+=0.08f)
        {
            DissolveEffect.SetFloat("_DissolveAmount", i);
            sprite.sharedMaterial = DissolveEffect;
            yield return new WaitForSeconds(0.05f);
        }
        GameObject.FindGameObjectWithTag("Player").transform.position = Vector3.zero;
        Camera.main.transform.position = new Vector3(0,0, Camera.main.transform.position.z);
        SceneManager.LoadScene(SceneName);
    }
    public IEnumerator BackDissolve()
    {
        if (Camera.main.transform.GetChild(0).GetComponent<SpriteRenderer>() != null)
        {
            sprite = Camera.main.transform.GetChild(0).GetComponent<SpriteRenderer>();
        }
        Material DissolveEffect = Instantiate(sprite.material);
        DissolveEffect.SetFloat("_DissolveAmount", 1.7f); 
        sprite.sharedMaterial = DissolveEffect;
        for (float i = 1.7f; i > -0.1f; i -= 0.08f)
        {
            DissolveEffect.SetFloat("_DissolveAmount", i);
            sprite.sharedMaterial = DissolveEffect;
            yield return new WaitForSeconds(0.05f);
        }
    }

    //사운드 관련
    public AudioManager audioManager = null;

    //점수 관련
    public int TotalScore = 0;//메인
    public int StageScore = 0;//스테이지 100
    public int EnemyScore = 0;//적 1
    public int PlusPScore = 0;//환호 50
    public int MinusPScore = 0;//야유 -30
    public int NewStoryScore = 0;//새로운결말 + 상세설정 필요 500

    public int ScoreOutPut(int Menu)
    {
        TotalReset();
        switch (Menu)
        {
            case 0:
                return StageScore;
            case 1:
                return EnemyScore;
            case 2:
                return NewStoryScore;
            case 3:
                return PlusPScore;
            case 4:
                return MinusPScore;
            case 5:
                return TotalScore;
            default:
                Debug.LogError("점수 뽑는데 데이터 관련 문제 있음");
                break;
        }
        return 0;
    }
    public void ScoreInPut(int ScoreMenu,int ScoreNUM)
    {
        switch (ScoreMenu)
        {
            case 0:
                StageScore += ScoreNUM;
                break;
            case 1:
                EnemyScore += ScoreNUM;
                break;
            case 2:
                PlusPScore += ScoreNUM;
                break;
            case 3:
                MinusPScore -= ScoreNUM;
                break;
            case 4:
                NewStoryScore += ScoreNUM;
                break;
            default:
                Debug.LogError("점수 적립 정상적으로 진행되지 않습니다. ");
                break;
        }
    }
    public void TotalReset()
    {
        TotalScore = StageScore + EnemyScore + PlusPScore + MinusPScore + NewStoryScore;
    }
}
