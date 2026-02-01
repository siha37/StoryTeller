using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharkMove : MonoBehaviour
{
    [Header("V")]
    public float Speed;
    public float Damage;
    Transform tf;

    private void Start()
    {
        tf = transform;
        Speed *= -1;
    }

    private void Update()
    {
        tf.Translate(Vector3.right * Speed * Time.deltaTime);
    }
    private void OnTriggerStay2D(Collider2D col)
    {
        if(col.gameObject.tag =="Player")
        {
            col.gameObject.GetComponent<PlayerInfo>().Damage(Damage);
        }
    }
}
