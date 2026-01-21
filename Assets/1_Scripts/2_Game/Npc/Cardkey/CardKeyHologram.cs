using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardKeyHologram : MonoBehaviour
{
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    SpriteRenderer sr;
    [SerializeField]
    private SpriteRenderer activeHologram, hologramChar;
    CrossGatePasswd crossGatePw;

    [SerializeField]
    private List<string> nameList, talkList;

    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private GameObject guideMark, clickZ;

    [SerializeField]
    private float detactRange;

    private bool isDetact, guideTalk;
    public bool guideTrigger;
    public int cardKeyGuideNum;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
        crossGatePw = GameObject.Find("Password").GetComponent<CrossGatePasswd>();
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
        activeHologram.gameObject.SetActive(isDetact);
        hologramChar.gameObject.SetActive(isDetact);
        if (activeHologram.gameObject.activeSelf)
        {
            activeHologram.color = isDetact ? new Color(1, 1, 1, .3f) : Color.white;
            hologramChar.color = isDetact ? new Color(1, 1, 1, .3f) : Color.white;
        }
        clickZ.SetActive(isDetact);
        guideMark.SetActive(cardKeyGuideNum == 1 || cardKeyGuideNum == 3);
    }

    private void SendListToDialogue()
    {
        if (isDetact && Input.GetKeyDown(KeyCode.Z))
        {
            if (cardKeyGuideNum == 0) {
                List<string> nameListG, talkListG;
                talkListG = new List<string> {"저 앞에 보이는 건물이 바로 네오회사야","지쳤겠지만 조금 더 힘내줘","그래","당연하지!"};
                 nameListG = new List<string> {"알테르","알테르","다니엘","셀레나"};
                dialogueManager.SetDialogueData(nameListG, talkListG);
            }
            else { 
            //디폴트 => 건물이 어쩌구
            if (cardKeyGuideNum == 1)
            {
                cardKeyGuideNum = 2;
            }
            else if (cardKeyGuideNum == 2)
            {//카드키 찾기 시작! 카드키 주우면 가이드 넘버 3
                talkList = new List<string> { "아직 카드키를 찾지 못한것 같아", "경비 로봇을 더 쓰러뜨려봐." };
                nameList = new List<string> { "알테르", "알테르" };
            }
            else if (cardKeyGuideNum == 5)
            {
                talkList = new List<string> { "......." };
                nameList = new List<string> { "홀로그램 전화" };
            }
            else if (cardKeyGuideNum >= 3)
            {// 카트키 주웠을때
                talkList = new List<string> { "카드키를 얻었구나. 잘했어. 들어가면 경비가 더 삼엄해졌을 거야. 준비 단단히 하고 출발하자!", "그래! 네 덕분에 여기까지 올 수 있었어. 정말 고마워!", "뭐, 당연히 도와줘야 할 일이었는걸.", "아마 안에서 경호 로봇을 만날 수 있을거야.", "그걸 쓰러뜨리면 네트워크실을 열 수 있는 키를 얻을 수 있어.", "이제 안에는 홀로그램 전화기가 없으니 나랑 연락을 하기 어려울 거야.", "나도 이제 그리로 출발할 거야.", "알겠다. 고마워.", "그럼… 행운을 빌게." };
                nameList = new List<string> { "알테르", "셀레나", "알테르", "알테르", "알테르", "알테르", "알테르", "다니엘", "알테르" };
                cardKeyGuideNum = 4;
            }
            dialogueManager.SetDialogueData(nameList, talkList);
            }
            dialogueManager.PanelOn();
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
}
