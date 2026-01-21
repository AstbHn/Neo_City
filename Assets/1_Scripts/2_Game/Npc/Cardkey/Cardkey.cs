using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cardkey : MonoBehaviour
{
    CardkeyUI cardkeyUI;
    CardKeyHologram cardKeyHologram;
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    GuideManage guide;

    [SerializeField]
    private List<string> nameList, talkList;
    
    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private GameObject guideMark, clickZ,cardKeyPanel;

    [SerializeField]
    private int guideNum;

    [SerializeField]
    private float detactRange;

    private bool isDetact;

    private void Start()
    {
        cardKeyHologram = FindObjectOfType<CardKeyHologram>();
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
        guide = GameObject.Find("GameManager").GetComponent<GuideManage>();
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
        if (Input.GetKeyDown(KeyCode.Escape) && cardKeyPanel.activeSelf)
        {
            cardkeyUI = FindObjectOfType<CardkeyUI>();
            cardkeyUI.setDefault();
            PanelOff();
        }
        if(cardKeyPanel.activeSelf) GameManager.isPause = true;
    }

    private void NpcState()
    {
        clickZ.SetActive(isDetact);
        guideMark.SetActive(cardKeyHologram.cardKeyGuideNum==0 || cardKeyHologram.cardKeyGuideNum == 4);
    }

    private void SendListToDialogue()
    {
        if (isDetact && Input.GetKeyDown(KeyCode.Z))
        {
            if (cardKeyHologram.cardKeyGuideNum < 4)
            {
                if (cardKeyHologram.cardKeyGuideNum == 0) cardKeyHologram.cardKeyGuideNum = 1;
                if (cardKeyHologram.cardKeyGuideNum == 2) {//카트키 낫 게또
                    return;
                }
                if (cardKeyHologram.cardKeyGuideNum == 3)
                {//카드키 게또
                 return;
                }
                dialogueManager.SetDialogueData(nameList, talkList);
                dialogueManager.PanelOn();
            }
            else if (cardKeyHologram.cardKeyGuideNum == 4)
            {
                //판넬 온
                GameManager.isPause = true;
                cardKeyPanel.SetActive(true);
            }
        }
    }
    public void PanelOff() {
        cardKeyPanel.SetActive(false);
        GameManager.isPause = false;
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
