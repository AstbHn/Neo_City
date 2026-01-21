using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SemiBossTrigger : MonoBehaviour
{
    CameraScript cameraScript;
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    SemiBoss semiBoss;
    GameManager gameManager;
    GuideManage guideManage;

    [SerializeField]
    private List<string> nameList, talkList, nameList1, talkList1, nameList2, talkList2;
    
    [SerializeField]
    private GameObject fadePanel,dialoguePanel,semiBossObj;

    public bool bossDead;
    private bool trigger1, trigger2, trigger3;

    private void Start()
    {
        guideManage=FindObjectOfType<GuideManage>();
        semiBoss = FindObjectOfType<SemiBoss>();
        cameraScript = GameObject.Find("MainCamera").GetComponent<CameraScript>();
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }
    private void Update()
    {
        if (fadePanel.activeSelf == false && GameManager.triggerActing)
        {
            GameManager.isPause = true;
            playerManageMent.curPlayChar.transform.position += Vector3.right * 900f * Time.deltaTime;
        }
        if (semiBoss.isDead && bossDead == false) {
            bossDead = true;
            if (gameManager.clearSemi == false)
                StartCoroutine(StopFight());
        }
    }
    IEnumerator StopFight() { 
        yield return null;
        GameManager.isPause = true;
        dialogueManager.SetDialogueData(nameList2, talkList2);
        dialogueManager.PanelOn();
        StartCoroutine(ZoomIn());
        yield return new WaitUntil(() => dialoguePanel.activeSelf == false);
        gameManager.clearSemi = true;
        guideManage.guideNum =4;
        guideManage.NextGuide(4);
    }
    public IEnumerator FirghtReadyTrigger() {
        GameManager.isPause= true;
        GameManager.triggerActing = true;
        playerManageMent.sr.flipX = true;
        yield return new WaitUntil(() => trigger1);
        GameManager.triggerActing = false;
        playerManageMent.curPlayChar.transform.position += Vector3.zero * 0 * Time.deltaTime;
        dialogueManager.SetDialogueData(nameList, talkList);
        dialogueManager.PanelOn();
        yield return new WaitUntil(() => dialoguePanel.activeSelf ==false);
        StartCoroutine(ZoomOut());
        yield return new WaitUntil(() => trigger2);
        dialogueManager.SetDialogueData(nameList1, talkList1);
        dialogueManager.PanelOn();
        yield return new WaitUntil(() => dialoguePanel.activeSelf == false);
        StartCoroutine(SemiBossFightReady());
    }
    IEnumerator ZoomOut() {
        while (cameraScript.cam.orthographicSize < 750) {
            cameraScript.cam.orthographicSize += 10;
            yield return null;
        }
        cameraScript.SetSize();
        cameraScript.setBound();
        trigger2= true;
    }
    IEnumerator ZoomIn() {
        while (cameraScript.cam.orthographicSize > 540)
        {
            cameraScript.cam.orthographicSize -= 10;
            yield return null;
        }
        cameraScript.SetSize();
        cameraScript.setBound();
    }
    IEnumerator SemiBossFightReady() {
        float posY = semiBossObj.transform.position.y;
        while (trigger3 == false)
        {
            posY -= 30;
            semiBossObj.transform.position = new Vector2(semiBossObj.transform.position.x, posY);
            yield return null;
        }
        GameManager.isPause = false;
        //세미보스 파이트 키고 스킬 사용
        semiBoss.isFight = true;
        StartCoroutine(playerManageMent.FlyPlayer(playerManageMent.curPlayChar.transform.position.x - transform.position.x > 0));
        semiBoss.useSkill();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player") {
            trigger1 = true;
            transform.localPosition = new Vector3(460,-515);
        }
        if (collision.gameObject.tag == "SemiBoss") {
            trigger3 = true;
        }
    }
}
