using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CrossGatePasswd : MonoBehaviour
{
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    GuideManage guide;
    CrossGateHologram crossGateHologram;

    public int[] correctPw;
    public int[] foundPw;
    private int[] insertPw;

    [SerializeField]
    private Image[] lightImages;
    [SerializeField]
    private Sprite[] lightSprites;

    [SerializeField]
    private List<string> nameList, talkList;

    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private GameObject guideMark, clickZ,keypadPanel;

    [SerializeField]
    private float detactRange;

    private int count;

    private bool isDetact;
    private bool successPw;

    public bool delay;
    private void Start()
    {
        correctPw = new int[4] { 1, 2, 2, 5 };
        insertPw = new int[4] { 0, 0, 0, 0 };
        crossGateHologram = GameObject.Find("CrossGateHologram").GetComponent<CrossGateHologram>();
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
        guide = GameObject.Find("GameManager").GetComponent<GuideManage>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        if (crossGateHologram.crossGateGuideNum <= 1)
        {
            foundPw = new int[4] { 0, 0, 0, 0 };
        }
    }
    private void Update()
    {
        if (GameManager.isPause == false)
        {
            DetactPlayer();
            NpcState();
            SendListToDialogue();
        }
        if (keypadPanel.activeSelf) {
            GameManager.isPause = true;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                closeKeypad();
            }
        }
    }

    private void NpcState()
    { 
        clickZ.SetActive(isDetact);
        guideMark.SetActive(crossGateHologram.crossGateGuideNum ==0 || crossGateHologram.crossGateGuideNum == 2);
    }
    private void SendListToDialogue()
    {
        if (isDetact && Input.GetKeyDown(KeyCode.Z))
        {  
            if (crossGateHologram.crossGateGuideNum <= 1)
            {
                dialogueManager.SetDialogueData(nameList, talkList);
                dialogueManager.PanelOn();
                if (crossGateHologram.crossGateGuideNum == 0) crossGateHologram.crossGateGuideNum = 1;
            }
            else if (crossGateHologram.crossGateGuideNum == 2) {
                count = 0;
                insertPw = new int[4] { 0, 0, 0, 0 };
                foreach (Image lights in lightImages) {
                    lights.sprite = lightSprites[0];
                }
                GameManager.isPause = true;
                keypadPanel.SetActive(true);
            }
        }
    }
   
    public void InsertPassword(int insert) {
        insertPw[count] = insert;
        checking();
    }

    private void checking()
    {
        Debug.Log(insertPw[count]);
        if (insertPw[count] == correctPw[count])
        {
            lightImages[count].sprite = lightSprites[1];
            Debug.Log("올바른 답");
            if (count == 3) {
                StartCoroutine(PasswdClear());
            }
            count++;
        }
        else
        {
            StartCoroutine(ResetPasswd());
            Debug.Log("오답");
        }
    }
    private void closeKeypad() {
        if (delay == false)
        {
            keypadPanel.SetActive(false);
            GameManager.isPause = false;
        }
    }
    private void DetactPlayer()
    {
        isDetact = Physics2D.OverlapCircle(transform.position, detactRange, playerLayer);
    }
   
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detactRange);
    }
    private IEnumerator ResetPasswd()
    {
        delay = true;
        foreach (Image lights in lightImages)
        {
            lights.sprite = lightSprites[2];
        }
        insertPw = new int[4] { 0, 0, 0, 0 };
        count = 0;
        yield return new WaitForSecondsRealtime(.5f);
        foreach (Image lights in lightImages)
        {
            lights.sprite = lightSprites[0];
        }
        delay = false;
    }

    private IEnumerator PasswdClear() {
        delay = true;
        crossGateHologram.crossGateGuideNum = 3;
        yield return new WaitForSecondsRealtime(.5f);
        delay = false;
        guide.guideNum = 2;
        guide.NextGuide(2);
        closeKeypad();
    }
}
