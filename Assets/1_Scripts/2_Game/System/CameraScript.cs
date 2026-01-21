using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Collections.Unicode;

public class CameraScript : MonoBehaviour
{
    PlayerManageMent playerManageMent;
    MazeRunner runner;
    public Camera cam;
    [SerializeField]
    private GameObject target;
    private Vector3 targetPos;
    private Vector3 minBound;
    private Vector3 maxBound;

    public BoxCollider2D[] bound;

    public int boundInt = 0;

    private float halfWid;
    private float halfHei; 
    void Start()
    {
        cam = GetComponent<Camera>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        runner = FindObjectOfType<MazeRunner>();
        SetSize();
        setBound();
    }
    void LateUpdate()
    {
        target = boundInt==5? runner.gameObject : playerManageMent.curPlayChar;
        if(playerManageMent.switching == false)
            cameraChase();
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    public void SetSize()
    {
        halfHei = cam.orthographicSize;
        halfWid = halfHei * Screen.width / Screen.height;
    }
    public void setBound()
    {
        minBound = bound[boundInt].bounds.min;
        maxBound = bound[boundInt].bounds.max;
    }
    private void cameraChase()
    {
        if (target != null)
        {
            targetPos.Set(target.transform.position.x + 300, target.transform.position.y, this.transform.position.z);// 카메라의 목표 위치를 바운드 내로 제한
            float clampedX = Mathf.Clamp(targetPos.x, minBound.x + halfWid, maxBound.x - halfWid); // 카메라 X값 범위
            float clampedY = Mathf.Clamp(targetPos.y, minBound.y + halfHei, maxBound.y - halfHei); // 카메라 Y값 범위
            this.transform.position = new Vector3(clampedX, clampedY, this.transform.position.z);
        }
    }
}
