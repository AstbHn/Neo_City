using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class KioskScript : MonoBehaviour
{
    
    private ComputerScript alter;
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    SpriteRenderer sr;
    [SerializeField]
    private KioskPanelScript kioskPanel;

    [SerializeField]
    private List<string> nameList, talkList;

    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private GameObject clickZ;

    [SerializeField]
    private float detactRange;

    private bool isDetact;

    public bool isTalk;

    public Vector3 savePos;

    private void Start()
    {
        alter= FindObjectOfType<ComputerScript>();
        sr = GetComponent<SpriteRenderer>();
        savePos = new Vector3(transform.position.x-200,transform.position.y-100,0);
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
    }

    private void Update()
    {
        if (GameManager.isPause == false)
        {
            NpcState();
            DetactPlayer();
            SendListToDialogue();
            kioskPanelOn();
        }
    }

    private void kioskPanelOn()
    {
        if (isTalk && dialogueManager.dialoguePanel.activeSelf == false) {
            kioskPanel.kiosk = this.GetComponent<KioskScript>();
            kioskPanel.KioskPanelOn();
        }
    }

    private void NpcState() {
        sr.color = isDetact ? new Color(1, 1, 1, .3f) : Color.white;
        gameObject.name = isDetact ? "saveKiosk" : "Kiosk";
        clickZ.SetActive(isDetact);
    }
    private void SendListToDialogue()
    {
       
        if (isDetact && Input.GetKeyDown(KeyCode.Z))
        {
            if (alter.alterBot.activeSelf)
            {
                nameList = new List<string> { "키오스크" };
                talkList = new List<string> { "비상상황 발생으로 사용이 중지되었습니다." };
                dialogueManager.SetDialogueData(nameList, talkList);
                dialogueManager.PanelOn();
            }
            else
            {
                dialogueManager.SetDialogueData(nameList, talkList);
                dialogueManager.PanelOn();
                isTalk = true;
            }
        }
    }
    private void DetactPlayer()
    {
        isDetact = Physics2D.OverlapCircle(transform.position, detactRange, playerLayer);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detactRange);
    }
}
