using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    FadeManage fadeManage;
    CameraScript cameraScript;
    PlayerManageMent playerManagement;
    [SerializeField]
    LayerMask playerLayer;
    [SerializeField]
    private GameObject clickZ;
    [SerializeField]
    private Vector2 transPos;
    [SerializeField]
    private float detactRange;
    [SerializeField]
    private int setBoundNum;
    private bool isDetact;
    private bool isMove;
    private void Start()
    {
        cameraScript = FindObjectOfType<CameraScript>();
        playerManagement = FindObjectOfType<PlayerManageMent>();
        fadeManage = FindObjectOfType<FadeManage>();
    }
    private void Update()
    {
        DetactPlayer();
        clickZ.SetActive(isDetact);
        if (isDetact && Input.GetKeyDown(KeyCode.Z)) {
            StartCoroutine(ElevatorAct());
        }
        if (isMove) {
            GameManager.isPause = true;
        }
    }

    private IEnumerator ElevatorAct()
    {
        isMove = true;
        fadeManage.potalScript = GetComponent<PotalScript>();
        cameraScript.boundInt = setBoundNum;
        StartCoroutine(fadeManage.FadeIn());
        yield return new WaitForSecondsRealtime(.5f);
        cameraScript.setBound();
        playerManagement.curPlayChar.transform.position = transPos;
        isMove = false;
        StartCoroutine(fadeManage.FadeOut());
    }

    private void DetactPlayer()
    {
        isDetact = Physics2D.OverlapCircle(transform.position, detactRange, playerLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detactRange);
    }
}
