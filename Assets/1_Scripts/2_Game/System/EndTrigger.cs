using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndTrigger : MonoBehaviour
{
    PlayerManageMent playerManageMent;
    MazeScript mazeScript;
    DialogueManager dialogueManager;
    [SerializeField]
    private GameObject escape;
    [SerializeField]
    private List<string> nameList, talkList;
    [SerializeField]
    private int sec, mSec;
    [SerializeField]
    private Text timerText,credit;
    [SerializeField]
    private bool timerStart,ending;
    [SerializeField]
    private Image fadePanel;
    public bool isClear;

    private bool isEnd;
    [SerializeField]
    private Text endText;
    [SerializeField]
    private GameObject clickZ;
    private int index;
    [SerializeField]
    private string[] strings;

    private void Start()
    {
        playerManageMent =FindObjectOfType<PlayerManageMent>();
        mazeScript = FindObjectOfType<MazeScript>();
        dialogueManager =FindObjectOfType<DialogueManager>();
    }
    private void Update()
    {
        if (timerStart) {
            timerText.text = $" {sec} : {mSec }";
        }
        if (isClear&&isEnd == true && Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(endingMent());
        }
    }
    public IEnumerator Escape() {
        dialogueManager.SetDialogueData(nameList, talkList);
        dialogueManager.PanelOn();
        yield return new WaitUntil(() => dialogueManager.dialoguePanel.activeSelf == false);
        escape.SetActive(true);
        timerText.gameObject.SetActive(true) ;
        timerStart = true;
        while (sec > 0 || mSec > 0) {
            if (sec > 0 && mSec == 0) {
                sec--;
                mSec = 100;
            }
            mSec--;
            if (isClear) break;
            yield return new WaitForSecondsRealtime(0.01f);
        }
        if (sec <= 0 && mSec <= 0) {
            mazeScript.mazeActing = false;
            GameManager.isPause = true;
            nameList = new List<string> { "다니엘", "셀레나" };
            talkList = new List<string> { "거 미로 한번 참 어렵네.", "이것이... 죽음인가!(근엄)" };
            dialogueManager.SetDialogueData(nameList, talkList);
            dialogueManager.PanelOn();
            yield return new WaitUntil(() => dialogueManager.dialoguePanel.activeSelf == false);
            StartCoroutine(playerManageMent.DeadPlayer());
        }
    }
    public IEnumerator clearMaze()
    {
        nameList = new List<string> { "시스템","셀레나","다니엘"};
        talkList = new List<string> { "경비가 해제 됩니다.","됐다!","어서 우리도 나가자" };
        dialogueManager.SetDialogueData(nameList, talkList);
        dialogueManager.PanelOn();
        fadePanel.gameObject.SetActive(true);
        yield return new WaitUntil(() => dialogueManager.dialoguePanel.activeSelf == false);
        Color a = fadePanel.color;
        while (a.a < 1f)
        { // 페이드 인
            a.a += 0.1f;
            fadePanel.color = a;
            yield return new WaitForSeconds(0.05f);
        }
        nameList = new List<string> {"셀레나","다니엘","셀레나","다니엘","셀레나","셀레나","다니엘","다니엘","셀레나","다니엘","다니엘"};
        talkList = new List<string> {"...","왜 그래?","우리 부모님을 죽인 사람을 그냥 놓쳐버렸네","걱정마. 내가 아까 컴퓨터 안에 있던 자료를 좀 빼왔어.","정말이야?","이제 어떻게 하게?","일단 이걸 언론사에 전달할거야","진실을 세상에 알려야지.",
        "그런다고 알테르를 잡을 수 있을까?","그건 아마 어려울거야.","아쉽지만 그 녀석을 다시 마주치길 기대해야지."};
        dialogueManager.SetDialogueData(nameList, talkList);
        dialogueManager.PanelOn();
        yield return new WaitUntil(() => dialogueManager.dialoguePanel.activeSelf == false);

        StartCoroutine(endingMent());
    }
    public IEnumerator endingMent()
    {
        endText.gameObject.SetActive(true);
        yield return null;
        isEnd = false;
        clickZ.SetActive(false);
        if (index > 0)
            endText.text += "\n\n";
        foreach (char c in strings[index])
        {
            endText.text += c;
            yield return new WaitForSecondsRealtime(.01f);
        }

        if (index >= strings.Length - 1) { yield return new WaitForSecondsRealtime(3f); StartCoroutine(Credit()); }
        else
        {
            isEnd = true;
            clickZ.SetActive(true);
        }
        index++;
    }
    public IEnumerator Credit() {
        endText.gameObject.SetActive(false);
        credit.gameObject.SetActive(true);
        credit.text = "";
        string tmpString = "L 이형호 : \" 개 발 \"";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        tmpString = "\nU 엄태수 : 디자인 기획 - 몬스터,UI 디자인 - UX최적화 - 컷신 대본";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        tmpString = "\nP 박성민 : 총괄 기획 - 기획서 작성 - 컷신 대본 - 오디오 소스";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        tmpString = "\nP 박민서 : 플레이어, 몬스터, NPC 디자인 - 애니메이션";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        tmpString = "\nY 윤송현 : 맵, NPC, 맵 오브젝트 디자인 - 캐릭터 일러스트 ";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        tmpString = "\nL.U.P.P.Y : 세계관 시나리오 구성 - 게임 시스템 기획";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        credit.text = "";
        tmpString = "PROJECT : NEO_CITY \nTHANKS FOR PLAYING";
        foreach (char c in tmpString)
        {
            credit.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene("0_Main");
    }
}
