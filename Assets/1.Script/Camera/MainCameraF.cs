using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCameraF : MonoBehaviour
{

    public GameObject Player = null;

    public BoxCollider2D Bound;
    private Vector3 PlayerPosition;
    private Vector3 MinBound;
    private Vector3 MaxBound;

    private float halfWidth;
    private float halfHeight;

    private new Camera camera;

    public float MoveSpeed;
    public float minusY;
    public Vector2 BackGroundPos;

    //playerLight 관련
    public PlayerLight PlayerLight;

    private void Awake()
    {
        if (Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }
    }

    private void Start()
    {
        camera = GetComponent<Camera>();
        if (Bound != null)
        {
            MinBound = Bound.bounds.min;
            MaxBound = Bound.bounds.max;
        }
        halfHeight = camera.orthographicSize;
        halfWidth = halfHeight * Screen.width / Screen.height;
    }
    private void Update()
    {
        if (Player.gameObject != null)
        {
            PlayerPosition.Set(Player.transform.position.x, Player.transform.position.y - minusY, this.transform.position.z);
            Vector3 target = Vector3.Lerp(this.transform.position, PlayerPosition, MoveSpeed * Time.deltaTime);
            BackGroundPos = Vector2.zero;
            float AfterX = this.transform.position.x;
            float AfterY = this.transform.position.y;
            float clampedX = Mathf.Clamp(target.x, MinBound.x + halfWidth, MaxBound.x - halfWidth);
            float clampedY = Mathf.Clamp(target.y, MinBound.y + halfWidth, MaxBound.y - halfWidth);
            target.Set(clampedX,clampedY,target.z);
            this.transform.position = target;
            if (AfterX != clampedX && AfterX > MinBound.x + halfWidth && AfterX < MaxBound.x - halfWidth)//왼쪽으로 이동
            {
                BackGroundPos.x = clampedX - AfterX;
            }
            if(AfterY != clampedY)
            {
                BackGroundPos.y = clampedY - AfterY;
            }
        }
    }
    public void CameraReset()
    {
        PlayerLight.FindLight();
        camera = GetComponent<Camera>();
        MinBound = Bound.bounds.min;
        MaxBound = Bound.bounds.max;
        halfHeight = camera.orthographicSize;
        halfWidth = halfHeight * Screen.width / Screen.height;
    }
    public void CameraUpdate()
    {
        MinBound = Bound.bounds.min;
        MaxBound = Bound.bounds.max;
        halfHeight = camera.orthographicSize;
        halfWidth = halfHeight * Screen.width / Screen.height;
    }
}
