using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlowFishGround : MonoBehaviour
{
    public GameObject MyEnemy;
    public EnemyAI EnemyAI;

    private void Start()
    {
        EnemyAI = MyEnemy.GetComponent<EnemyAI>();
    }
    public void Destory()
    {
        Destroy(MyEnemy);
    }
    public void  AttackStart()
    {
        EnemyAI.StartPlayerAttack();
    }
    public void EndAttack()
    {
        EnemyAI.EndPlayerAttack();
    }
}
