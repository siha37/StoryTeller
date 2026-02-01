using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HillShop : MonoBehaviour
{
    [Header("OBJ")]
    public GameObject HillParticle;
    public TextMeshPro E_text;
    private GameObject PlayerOBJ;

    [Header("V")]
    private int HillCount = 0; 

    private void LateUpdate()
    {
        if (HillCount == 0)
        {
            if (Input.GetKeyDown(KeyCode.E) && PlayerOBJ != null)
            {
                HillCount++;
                GameObject Pt = Instantiate(HillParticle, PlayerOBJ.transform.position, Quaternion.identity, PlayerOBJ.transform);
                StartCoroutine(PtDel(Pt));
                PlayerOBJ.GetComponent<PlayerInfo>().Hill(20);
            }
        }
        else
        {
            E_text.gameObject.SetActive(false);
        }
    }

    IEnumerator PtDel(GameObject Pt)
    {
        yield return new WaitForSeconds(4);
        Destroy(Pt);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            PlayerOBJ = col.gameObject;
            E_text.gameObject.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            PlayerOBJ = null;
            E_text.gameObject.SetActive(false);
        }
    }
}
