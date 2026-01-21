using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Diagnostics;
using Unity.VisualScripting;

public class PlayerManageMent : MonoBehaviour
{
    public SpriteRenderer sr;

    [SerializeField]
    private Selena selenaScript;
    [SerializeField]
    private Daniel danielSCript;

    public  Vector3 moveDir = Vector3.zero;

    [SerializeField]
    private LayerMask[] wallLayer;

    [SerializeField]
    private Sprite[] hps,characters,atkSprites,uiColors; // 셀 메인, 셀 서브, 다 메인, 다 서브 | 셀, 다

    [SerializeField]
    private Image tagCoolTimePanel,skillCoolTimePanel,atkCoolTimePanel,mainHp,subHp,curCharImage,subCharImage,
                  frameA,frameS,uiWindowColor;

    public Image ultFilled;

    [SerializeField]
    private GameObject ultPanel,mc;

    [SerializeField]
    private GameObject selena, daniel,deathPanel;

    public GameObject curPlayChar,cloneChar,statusPanel;

    [SerializeField]
    private float playerSpeed,selenaMaxHp,danielMaxHp,selenaSkillCoolTime, danielSkillCoolTime, selenaAtkCoolTime, danielAtkCoolTime,detactRange,flyingSpeed;
    private float defaultSpeed;
    private float tagCoolTime,selenaCool,danielCool,selenaAtkCool,danielAtkCool;

    
    
    public float selenaHp, danielHp;

   
    private bool waitForTagCoolTime;
    private bool waitForSelenaSkillCool;
    private bool waitForDanielSkillCool; 
    private bool waitForSelenaAtkCool;
    private bool waitForDanielAtkCool;
    private bool isDead;

    public bool isFight;
    public bool[] detactWall; //상하좌우
    public bool isTag;
    public bool switching;
    public bool action;
    public bool hited;
    public bool isFly;
    /*===========================================================================================*/
    private void Start()
    {
        defaultSpeed = 750f;
        curPlayChar = isTag ? daniel : selena;
        cloneChar = isTag ? selena : daniel; 
        if (DataManager.Instance == null)
        {//이어하기시가 아닐 시
            selenaHp = selenaMaxHp;
            danielHp = danielMaxHp;
        }
        sr = curPlayChar.GetComponent<SpriteRenderer>();
        StartCoroutine(Recovering());
    }
    private void Update()
    {
        if (uiWindowColor.gameObject.activeSelf)
        {
            SetPlayerState();
            if (action == false && GameManager.isPause == false)
            {
                PlayerMove();
                PlayerTag();
                PlayerSkill();
                DeathPlayer();
            }
            UiWindow();
        }
        DetactWallLayer();
    }
    private void DetactWallLayer()
    {
        detactWall[0] = Physics2D.OverlapCircle(curPlayChar.transform.position,detactRange,wallLayer[0]);
        detactWall[1] = Physics2D.OverlapCircle(curPlayChar.transform.position, detactRange, wallLayer[1]);
        detactWall[2] = Physics2D.OverlapCircle(curPlayChar.transform.position, detactRange, wallLayer[2]);
        detactWall[3] = Physics2D.OverlapCircle(curPlayChar.transform.position, detactRange, wallLayer[3]);
    }//이동 시 벽감지
    private void UiWindow()
    {
        if (statusPanel.activeSelf)
        {
            curCharImage.sprite = isTag ? characters[1] : characters[0];
            subCharImage.sprite = isTag ? characters[0] : characters[1];
            mainHp.sprite = isTag ? hps[2] : hps[0];
            subHp.sprite = isTag ? hps[1] : hps[3];
            mainHp.fillAmount = isTag ? (danielHp/danielMaxHp) : (selenaHp/selenaMaxHp);
            subHp.fillAmount = isTag ? (selenaHp / selenaMaxHp) : (danielHp / danielMaxHp);
            tagCoolTimePanel.fillAmount = tagCoolTime;
            skillCoolTimePanel.fillAmount = (isTag ? danielCool : selenaCool) / (isTag ? danielSkillCoolTime : selenaSkillCoolTime);
            atkCoolTimePanel.fillAmount = (isTag ? danielAtkCool : selenaAtkCool) / (isTag ? danielAtkCoolTime : selenaAtkCoolTime);
            frameA.sprite = isTag ? atkSprites[0] : atkSprites[1];
            frameS.sprite = isTag ? atkSprites[2] : atkSprites[3];
            uiWindowColor.sprite = isTag ? uiColors[0] : uiColors[1];
        }
    }//캔버스 캐릭터 UI 설정
    private void PlayerSkill()
    {
        if (switching == false)
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                if (isTag == false && waitForSelenaSkillCool == false)
                {
                    action = true;
                    waitForSelenaSkillCool = true;
                    StartCoroutine(SelenaSkillCoolTimeCoroutine());
                    StartCoroutine(selenaScript.SelenaSkillAct());
                }
                if (isTag == true && waitForDanielSkillCool == false)
                {
                    action = true;
                    waitForDanielSkillCool = true;
                    StartCoroutine(DanielSkillCoolTimeCoroutine());
                    StartCoroutine(danielSCript.DanielSkillAct());
                }
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                if (isTag == false && waitForSelenaAtkCool == false)
                {
                    action = true;
                    waitForSelenaAtkCool = true;
                    StartCoroutine(SelenaAtkCoolTimeCoroutine());
                    StartCoroutine(selenaScript.SelenaAttackAct());
                }
                if (isTag == true && waitForDanielAtkCool == false)
                {
                    action = true;
                    waitForDanielAtkCool = true;
                    StartCoroutine(DanielAtkCoolTimeCoroutine());
                    StartCoroutine(danielSCript.DanielAttackAct());
                }
            }
            if (ultFilled.fillAmount <=0.1f && Input.GetKeyDown(KeyCode.LeftShift) && GameManager.isPause ==false)
            {
                ultFilled.fillAmount = 1;
                GameManager.isPause = true;

                float height = Camera.main.orthographicSize * 2f;
                float width = height * Camera.main.aspect;

                GameObject obj = Instantiate(ultPanel,new Vector3 (mc.transform.position.x, mc.transform.position.y,0), Quaternion.identity);
                obj.transform.localScale = new Vector3(width, height, 1);
                UnityEngine.Debug.Log("궁극기 발동");
            }
        }
    }//플레이어 스킬
    private void SetPlayerState() {
        playerSpeed = isTag ? 1.2f : 1.3f;
        
    }//isTag에 따른 플레이어 상태 지정
    private void PlayerMove() {

            if (switching == false&&isFly==false)
            {
                moveDir = Vector3.zero;
                if (Input.GetKey(KeyCode.RightArrow) && detactWall[3] == false) moveDir += Vector3.right;
                if (Input.GetKey(KeyCode.LeftArrow) && detactWall[2] == false) moveDir += Vector3.left;
                if (Input.GetKey(KeyCode.UpArrow) && detactWall[0] == false) moveDir += Vector3.up;
                if (Input.GetKey(KeyCode.DownArrow) && detactWall[1] == false) moveDir += Vector3.down;
            }
            if (moveDir != Vector3.zero)
            {
                if (moveDir.x != 0)
                    sr.flipX = moveDir.x > 0;  // 방향 반전
                curPlayChar.transform.position += moveDir.normalized * playerSpeed * defaultSpeed *  Time.deltaTime * (switching ? 1.5f : 1)* flyingSpeed;
            }
    }//플레이어 이동 키코드 화살표
    private void PlayerTag() {
        if (Input.GetKeyDown(KeyCode.Tab) && waitForTagCoolTime == false) {
            waitForTagCoolTime = true;
            StartCoroutine(TagCoolTime());
            isTag = !isTag; //태그 불값 바꿈
            cloneChar.SetActive(true); // 클론 캐릭터 온
            cloneChar.transform.position = curPlayChar.transform.position;//클론캐릭터
            curPlayChar = isTag ? daniel : selena;
            cloneChar = isTag ? selena : daniel;
            switching = true;
            curPlayChar.transform.position = new Vector2(cloneChar.transform.position.x - 700, cloneChar.transform.position.y);
            StartCoroutine(TagPlayer());
            selenaScript.clone = !selenaScript.clone;
            danielSCript.clone = !danielSCript.clone;
            StopCoroutine(isTag ? selenaScript.SelenaSkillAct() : danielSCript.DanielSkillAct());
            StartCoroutine(isTag ? selenaScript.SelenaSkillAct() : danielSCript.DanielSkillAct());
            sr = curPlayChar.GetComponent<SpriteRenderer>();
        }
    } // 태그 입력 키코드 Tab
    private void DeathPlayer() {
        if ((selenaHp <= 0 || danielHp <= 0) && isDead == false) {
            StartCoroutine(DeadPlayer());
        }
    }//사망판정
    public void HitPlayer() {
        hited = true;
        Invoke("ReadyToHit",1f);
    }
    private void ReadyToHit() {
        hited = false;
    }
    public void FightBool() {
        CancelInvoke("OverFight");
        isFight = true;
        Invoke("OverFight",5f);
    }
    public void OverFight() {
        StartCoroutine(Recovering());
        isFight =false;
    }
    /*===========================================================================================*/
    private IEnumerator TagPlayer() {
        Collider2D collider = isTag ? daniel.GetComponent<Collider2D>() : selena.GetComponent<Collider2D>();
        collider.isTrigger = true;
        Vector3 tmpVec = cloneChar.transform.position;
        moveDir = Vector3.zero;
        moveDir += Vector3.right;
        yield return new WaitUntil(() => curPlayChar.transform.position.x >= tmpVec.x);
        collider.isTrigger = false;
        switching = false;
    } // 태그 액션
    private IEnumerator TagCoolTime() {
        tagCoolTime = 1;
        while (tagCoolTime > 0) {
            tagCoolTime -= GameManager.isPause ? 0 : 0.01f;
            yield return new WaitForSecondsRealtime(0.1f);
        }
        waitForTagCoolTime = false;
    } // 태그 쿨타임 돌리기 10초
    private IEnumerator SelenaSkillCoolTimeCoroutine() {
        selenaCool = selenaSkillCoolTime;
        while (selenaCool > 0) {
            selenaCool -= GameManager.isPause ? 0 : 0.1f;
            yield return new WaitForSecondsRealtime(0.1f);
        }
        waitForSelenaSkillCool = false;
    } // 셀레나 쿨타임 돌리기 인스펙터 창에서 입력
    private IEnumerator SelenaAtkCoolTimeCoroutine() {
        selenaAtkCool = selenaAtkCoolTime;
        while (selenaAtkCool > 0)
        {
            selenaAtkCool -= GameManager.isPause ? 0: 0.01f;
            yield return new WaitForSecondsRealtime(0.01f);
        }
        waitForSelenaAtkCool = false;
    } //셀레나 기본 공격 쿨타임 돌리기 인스펙터 창에서 입력
    private IEnumerator DanielSkillCoolTimeCoroutine()
    {
        danielCool = danielSkillCoolTime;
        while (danielCool > 0)
        {
            danielCool -= GameManager.isPause ? 0 : 0.1f;
            yield return new WaitForSecondsRealtime(0.1f);
        }
        waitForDanielSkillCool = false;
    } // 다니엘 쿨타임 돌리기 인스펙터 창에서입력
    private IEnumerator DanielAtkCoolTimeCoroutine()
    {
        danielAtkCool = danielAtkCoolTime;
        while (danielAtkCool > 0)
        {
            danielAtkCool -= GameManager.isPause ? 0 : 0.01f;
            yield return new WaitForSecondsRealtime(0.01f);
        }
        waitForDanielAtkCool = false;
    } // 다니엘 기본 공격 쿨타임 돌리기 인스펙터 창에서 입력
    
    /*===========================================================================================*/
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(curPlayChar.transform.position, detactRange);
    }//씬뷰에서 나타내기   
    public IEnumerator FirePlayer() {
        UnityEngine.Debug.Log("Fire");
        if (isTag)
            danielHp -= 75f;
        else
            selenaHp -= 75f;
        int timer = 5;
        while (timer > 0)
        {
            if (isTag)
                danielHp -= 7f;
            else
                selenaHp -= 7f;
            yield return new WaitForSecondsRealtime(1f);
            timer--;
            UnityEngine.Debug.Log("틱 대미지");
        }
    }
    public IEnumerator BoomPlayer() {
        int timer = 5;
        while (timer > 0)
        {
            if (isTag)
                danielHp -= 5f;
            else
                selenaHp -= 5f;
            yield return new WaitForSecondsRealtime(1f);
            timer--;
            UnityEngine.Debug.Log("틱 대미지");
        }
    }
    public IEnumerator Recovering() {

        while (isFight == false && GameManager.isPause == false)
        {
            if (selenaHp < selenaMaxHp)
                selenaHp += 5;
            if (danielHp < danielMaxHp)
                danielHp += 5;
            if (danielHp >= danielMaxHp && selenaHp >= selenaMaxHp) {
                selenaHp = selenaMaxHp; danielHp = danielMaxHp; break;
            }
            yield return new WaitForSecondsRealtime(1f);
        }
    }
    public IEnumerator DeadPlayer() {
        GameManager.isPause = true;
        isDead = true;
        //알테르와의 전투 중일떄 판단 해야함? 
        if (isTag)
            danielSCript.ani.SetTrigger("DoDead");
        else
            selenaScript.ani.SetTrigger("DoDead");
        yield return new WaitUntil(()=> isTag ? danielSCript.ani.GetCurrentAnimatorStateInfo(0).IsName("Death") && danielSCript.ani.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1 : selenaScript.ani.GetCurrentAnimatorStateInfo(0).IsName("Death") && selenaScript.ani.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1);
        deathPanel.SetActive(true);
    }
    public IEnumerator FlyPlayer(bool dir) {
        if (isTag)
            danielHp -= 10f;
        else
            selenaHp -= 10f;
        isFly = true;
        moveDir = Vector3.zero;
        flyingSpeed = 15f;
        if (isTag)
            danielSCript.ani.SetBool("IsFly",true);
        else
            selenaScript.ani.SetBool("IsFly", true);
        while (detactWall[2] == false && detactWall[3] == false)
        {
            moveDir += dir ? Vector3.right : Vector3.left;
            yield return null;
        }
        if (isTag)
            danielSCript.ani.SetBool("IsFly", false);
        else
            selenaScript.ani.SetBool("IsFly", false);
        flyingSpeed = 1f;
        isFly = false;
    }
}