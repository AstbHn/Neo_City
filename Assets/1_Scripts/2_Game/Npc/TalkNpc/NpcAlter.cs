using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class NpcAlter : MonoBehaviour
{
#if UNITY_EDITOR
    [ContextMenu("테스트용 대사 넣기")]
    private void AddDummyDialogue()
    {
        nameList = new List<string> { "알테르","다니엘","셀레나", "알테르", "다니엘", "셀레나" };
        talkList = new List<string> { "알테르 테스트용 대사입니다.", "다니엘 테스트용 대사입니다.", "셀레나 테스트용 대사입니다.", "알테르 테스트용 대사입니다.", "다니엘 테스트용 대사입니다.", "셀레나 테스트용 대사입니다." };
    }
#endif
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    SpriteRenderer sr;
    GuideManage guide;

    [SerializeField]
    private List<string> nameList, talkList;
    
    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private GameObject guideMark, clickZ;

    [SerializeField]
    private int guideNum;

    [SerializeField]
    private float detactRange;

    private bool isDetact,guideTalk;
    public bool guideTrigger;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();        
        guide = GameObject.Find("GameManager").GetComponent<GuideManage>();
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
    }
    private void Update()
    {        
        if (GameManager.isPause == false)
        {
            DetactPlayer();
            NpcState();            
            SendListToDialogue();
        }
    }

    private void NpcState()
    {
        sr.color = isDetact ? new Color(1, 1, 1, .3f) : Color.white;
        clickZ.SetActive(isDetact);
        guideMark.SetActive(!guideTalk && guide.guideNum< guideNum);
        if (guide.guideNum >= guideNum) guideTrigger = true;
        if (guideTalk && guideTrigger == false&&dialogueManager.dialoguePanel.activeSelf == false)
        {
            guideTrigger = true;
            guide.guideNum = guideNum;
            guide.NextGuide(guideNum);
        }
    }

    private void SendListToDialogue()
    {
        if (isDetact && Input.GetKeyDown(KeyCode.Z))
        {
            dialogueManager.SetDialogueData(nameList, talkList);
            dialogueManager.PanelOn();
            if(guideTalk == false) guideTalk = true;
        }
    }

    private void DetactPlayer() {
        isDetact = Physics2D.OverlapCircle(transform.position, detactRange,playerLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detactRange);
    }
}
