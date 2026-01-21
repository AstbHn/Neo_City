using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComputerScript : MonoBehaviour
{
    AlterBoss alterBoss;
    DialogueManager dialogueManager;
    public bool checkData;
    private bool triggerStart;
    private bool isDetact;
    [SerializeField]
    private float detactRange;
    [SerializeField]
    private LayerMask playerLayer;
    [SerializeField]
    private GameObject clickZ;
    public GameObject monitorPanel,alterNpc,alterBot;
    public List<string> nameList, talkList, nameList2,talkList2;
    [SerializeField]
    private GameObject networkGate;

    private bool checkRo = false;

    private void Start()
    {
        setDialogue();
        dialogueManager = FindObjectOfType<DialogueManager>();
    }
    private void Update()
    {
        if (GameManager.isPause == false && triggerStart == false)
        {
            DetactPlayer();
            if (isDetact && checkRo == false) { 
                checkRo = true;
                dialogueManager.SetDialogueData(nameList, talkList);
                dialogueManager.PanelOn();
            }
            if (isDetact&& checkRo && Input.GetKeyDown(KeyCode.Z) && dialogueManager.dialoguePanel.activeSelf == false)
            {
                monitorPanel.SetActive(true);
                GameManager.isPause = true;
            }
            clickZ.SetActive(isDetact);
        }
        if (checkData && monitorPanel.activeSelf == false&& triggerStart==false) { 
            triggerStart = true;
            StartCoroutine(FightAlterBot());
        }
    }
    private void DetactPlayer()
    {
        isDetact = Physics2D.OverlapCircle(transform.position, detactRange, playerLayer) && checkData == false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detactRange);
    }
    private void setDialogue() {
        nameList = new List<string> { "셀레나","다니엘" };
        talkList = new List<string> { "여기가 네트워크실이구나...","구경할 시간없어. 어서 그녀석의 기록을 확인해보자."};
        nameList2 = new List<string>{
            "다니엘",
            "셀레나",
            "다니엘",
            "알테르",
            "다니엘",
            "알테르 헥터",
            "알테르 헥터",
            "다니엘",
            "알테르 헥터",
            "알테르 헥터",
            "알테르 헥터",
            "셀레나",
            "알테르 헥터",
            "알테르 헥터",
            "알테르 헥터",
            "알테르 헥터",
            "알테르 헥터",
            "다니엘",
            "알테르 헥터",
            "알테르 헥터",
            "셀레나",
            "알테르 헥터",
            "알테르 헥터",
            "다니엘"

                };
        talkList2 = new List<string>{
            "...",
            "이게... 진실이라고?",
            "믿을 수 없어. 아니, 믿기 싫어",
            "이런... 이미 늦은거같네.",
            "너야? 너가 죽인 거야?",
            "다 봤구나?",
            "하하하하 이거 미안하게 됐네.",
            "왜 우리한테 이런일을 시켰던거지!?",
            "기왕 이렇게 된 거 다 말해줄게.",
            "내가 사고를 좀 쳐서, 삼촌한테 회사 접근 금지 조치를 당해버렸지 뭐야?",
            "물론 그중에 니들 부모님 일도 있었고.",
            "계속 지껄여봐.",
            "내가 그동안 회사에 해준 게 얼만데, 그렇다고 날 내쳐?",
            "그래서 네트워크실에서 회장, 그니까 삼촌이 구축한 네트워크를 해킹하고 내가 회사를 먹으려고 한 거야.",
            "그리고 회사 입구에서부터 막히는 날 대신해 너희를 이용한 거야.",
            "너희가 부모한테 유전자는 잘 받아서 적응형 전투 유전자를 발현시키기 쉽더라고.",
            "내 생각보다도 경호로봇을 빨리 잡는 바람에 내가 늦어버려서 막판에 일이 좀 꼬이긴 했다만.",
            "넌 혼좀 나야겠다.",
            "혼이나? 내가?",
            "니들이나 스스로를 걱정 좀 해야할거야. 이제 이 녀석을 상대해야하거든.",
            "이게 뭐야??",
            "내가 [네오]에 복수를 다짐한 이후로 조금씩 완성시켜온... 내 모든 지식과 기술력의 집합체.",
            "알테르봇 1호다!",
            "네 기술력은 모르겠고 확실히 작명 센스는 구린거같군."
        };

    }
    IEnumerator comTurnOn() {
        yield return new WaitUntil(() => dialogueManager.dialoguePanel.activeSelf == false);
    }
    IEnumerator FightAlterBot() { 
        alterNpc.SetActive(true);
        alterBot.SetActive(true);
        alterBoss = FindObjectOfType<AlterBoss>();
        GameManager.isPause = true;
        yield return new WaitForSecondsRealtime(2f);
        dialogueManager.SetDialogueData(nameList2, talkList2);
        dialogueManager.PanelOn();
        yield return new WaitUntil(()=> dialogueManager.dialoguePanel.activeSelf ==false);
        networkGate.layer = 10;
        alterBot.transform.localPosition = new Vector3(1000,0,0);
        alterNpc.SetActive(false);
        GameManager.isPause = false;
        yield return new WaitForSecondsRealtime(2f);
        alterBoss.UseSkillPage();
    //싸움시작
}
}
 