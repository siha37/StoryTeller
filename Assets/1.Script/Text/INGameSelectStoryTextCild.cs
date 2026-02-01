using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class INGameSelectStoryTextCild : MonoBehaviour
{
    public int num;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            transform.parent.GetComponent<INGameSelectStoryText>().ColPlayer(num);
        }
    }
}
