using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRandomStage : MonoBehaviour
{
    public GameObject Grid;
    public List<GameObject> TilePrefeb = new List<GameObject>();
    public int Count =2;

    public List<T> GetShuffleList<T>(List<T> list)
    {
        int random1, random2;
        T temp;

        for (int i = 0; i < list.Count; ++i)
        {
            random1 = Random.Range(0, list.Count);
            random2 = Random.Range(0, list.Count);

            temp = list[random1];
            list[random1] = list[random2];
            list[random2] = temp;
        }

        return list;
    }
    private void Start()
    {
        for (int j = 0; j < Count; j++)
        {
            TilePrefeb = GetShuffleList<GameObject>(TilePrefeb);
            for (int i = 0; i < TilePrefeb.Count; i++)
            {
                Instantiate(TilePrefeb[i], Grid.transform.position + new Vector3(42 * ((i + 1)+(5*j)), 0, 0), TilePrefeb[i].transform.rotation, Grid.transform);
            }
        }
    }
}
