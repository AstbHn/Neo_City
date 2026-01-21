using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossGateHologram : MonoBehaviour
{
    DialogueManager dialogueManager;
    PlayerManageMent playerManageMent;
    SpriteRenderer sr;
    CrossGatePasswd crossGatePw;
    GameManager gameManager;
    [SerializeField]
    private SpriteRenderer activeHologram, hologramChar;

    [SerializeField]
    private List<string> nameList, talkList;

    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private GameObject guideMark, clickZ;

    [SerializeField]
    private float detactRange;

    private bool isDetact, guideTalk,isFind;
    public bool guideTrigger;
    public int crossGateGuideNum;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        dialogueManager = GameObject.Find("GameManager").GetComponent<DialogueManager>();
        crossGatePw = GameObject.Find("Password").GetComponent<CrossGatePasswd>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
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
        if(crossGateGuideNum ==2) isFind = crossGatePw.foundPw[0] != 0 && crossGatePw.foundPw[1] != 0 && crossGatePw.foundPw[2] != 0 && crossGatePw.foundPw[3] != 0;        
        activeHologram.gameObject.SetActive(isDetact);
        hologramChar.gameObject.SetActive(isDetact);
        if (activeHologram.gameObject.activeSelf)
        {
            activeHologram.color = isDetact ? new Color(1, 1, 1, .3f) : Color.white; ;
            hologramChar.color = isDetact ? new Color(1, 1, 1, .3f) : Color.white; ;
        }
        clickZ.SetActive(isDetact);
        guideMark.SetActive(crossGateGuideNum == 1 || (crossGateGuideNum == 2/*겜메에서 파일이 존재하고 다 찾지 않았을때*/));
    }

    private void SendListToDialogue()
    {
        if (isDetact && Input.GetKeyDown(KeyCode.Z))
        {
            if (crossGateGuideNum == 1) {
                talkList = new List<string> { "여보세요? 알테르? 들려?", "응. 잘들려.", "번화가로 넘어가려는데… 차단기가 막고 있어!", "비밀번호가 필요한 거 같은데?","외곽 지역을 차단하는 차단기를 벌써….","엉? 뭐라고?","아니야, 아무것도.","주변에 [보안로봇 α]들이 알고 있을 거야.","보안로봇에게 가서 물어볼까?","쟤네가 알려주겠냐?","우선 [보안로봇 α]들을 처리하고, [메모리 카드]를 얻으면 나한테 가져와.","그러면 내가 한 번 풀어볼게." };
                nameList = new List<string> {"셀레나","알테르","셀레나","다니엘","알테르","셀레나","알테르","알테르","셀레나","다니엘","알테르", "알테르" };
                crossGateGuideNum = 2;
            }
            else if (crossGateGuideNum == 2 && isFind) {
                talkList = new List<string> {$"비밀번호는 \"{crossGatePw.foundPw[0]}{crossGatePw.foundPw[1]}{crossGatePw.foundPw[2]}{crossGatePw.foundPw[3]}\"(이)야","이걸로 차단기의 비밀번호를 풀 수 있을거야."};
                nameList = new List<string> {"알테르","알테르" };
            }
            else if (crossGateGuideNum == 2 && gameManager.memoryCardCnt>0/*파일이 있을때*/)
            {
                gameManager.memoryCardCnt--;
                int findMemory = Random.Range(0, 4);
                crossGatePw.foundPw[findMemory] = crossGatePw.correctPw[findMemory];
                talkList = new List<string> {"메모리 카드를 가져왔어.", "잠시만 기다려봐.",$"{findMemory+1}번째 값은 {crossGatePw.correctPw[findMemory]}이라고 하네.",$"지금까지 찾은건\"{crossGatePw.foundPw[0]}{crossGatePw.foundPw[1]}{crossGatePw.foundPw[2]}{crossGatePw.foundPw[3]}\"(이)야" };
                nameList = new List<string> {"다니엘", "알테르", "알테르", "알테르" };
            }
            else if (crossGateGuideNum == 2)
            { // 비밀번호 찾기
                talkList = new List<string> { "주변에서 [보안로봇 α]를 처리하고, [메모리 카드]를 얻으면 나한테 가져와","그러면 내가 한 번 풀어볼게."};
                nameList = new List<string> {"알테르", "알테르" };
            }
            else if (crossGateGuideNum >= 3) {
                talkList = new List<string> { "차단기 비밀 번호를 풀었어!", "잘했어. 이제 번화가로 이동하자.", "또 궁금하거나 무슨 일 있으면 연락해.", "알겠다." };
                nameList = new List<string> { "셀레나", "알테르", "알테르" ,"다니엘"};
            }
            dialogueManager.SetDialogueData(nameList, talkList);
            dialogueManager.PanelOn();
            if (guideTalk == false) guideTalk = true;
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
