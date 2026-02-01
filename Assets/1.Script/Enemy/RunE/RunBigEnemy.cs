using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunBigEnemy : MonoBehaviour
{
    private PlayerMove Player;
    public float BoundPower;
    public float Damage;
    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMove>();
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.tag == "Player")
        {
            Player.GetComponent<PlayerInfo>().Damage(Damage);
            col.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector3(1,1.5f,0)* BoundPower,ForceMode2D.Force);
        }
    }
}
