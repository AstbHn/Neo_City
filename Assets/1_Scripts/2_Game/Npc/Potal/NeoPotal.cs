using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeoPotal : MonoBehaviour
{
    SemiBossTrigger semiBossTrigger;
    FadeManage fade;
    PlayerManageMent playerManagement;
    CameraScript cameraScript;
    [SerializeField]
    private int setBoundNum;
    [SerializeField]
    private Transform setPlayerPos;
    public bool isMove;
    private void Start()
    {
        semiBossTrigger = FindObjectOfType<SemiBossTrigger>();
        fade = FindObjectOfType<FadeManage>();
        cameraScript = FindObjectOfType<CameraScript>();
        playerManagement = FindObjectOfType<PlayerManageMent>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && isMove == false)
        {
            StartCoroutine(moveMap());
        }
    }
    private IEnumerator moveMap()
    {
        isMove = true;
        fade.potalScript = GetComponent<PotalScript>();
        cameraScript.boundInt = setBoundNum;
        StartCoroutine(fade.FadeIn());
        yield return new WaitForSecondsRealtime(.5f);
        cameraScript.setBound();
        playerManagement.curPlayChar.transform.position = setPlayerPos.position;
        StartCoroutine(fade.FadeOut());
        isMove = false;
        StartCoroutine(semiBossTrigger.FirghtReadyTrigger());
    }
}
