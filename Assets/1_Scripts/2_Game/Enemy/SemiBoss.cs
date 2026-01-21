using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static System.Collections.Specialized.BitVector32;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class SemiBoss : MonoBehaviour
{
    [SerializeField]
    private GameObject fireSection;
    GuideManage guideManage;
    Animator animator;
    PlayerManageMent playerManagement;
    SpriteRenderer sr;
    Collider2D c2d;
    CameraScript cameraScript;
    GameManager gameManager;

    [SerializeField]
    private GameObject securityA, securityB,hpUI;
    [SerializeField]
    private Transform spwanPos;
    [SerializeField]
    private Image filledHpBar;
    [SerializeField]
    private float curHp, maxHp, skillCoolTime;
    [SerializeField]
    private GameObject fireEffect;


    public bool isFight,isDead,isAction;

    private void Start()
    {
        StartCoroutine(DelayStart());
    }
    IEnumerator DelayStart()
    {
        cameraScript = FindObjectOfType<CameraScript>();
        guideManage = FindObjectOfType<GuideManage>();
        animator = GetComponent<Animator>();
        playerManagement = FindObjectOfType<PlayerManageMent>();
        sr = GetComponent<SpriteRenderer>();
        c2d = GetComponent<Collider2D>();
        gameManager = FindObjectOfType<GameManager>();
        yield return null;
        if (guideManage.guideNum >= 4)
        {
            isDead = true;
            this.transform.localPosition = new Vector2(460, -30);
        }
        else curHp = maxHp;
    }

    private void Update()
    {
        UiShhow();
        fireSection.transform.localPosition = sr.flipX ? new Vector2(855,-308) : new Vector2(-65,-308);
    }

    private void UiShhow()
    {
        if(hpUI.activeSelf)
            filledHpBar.fillAmount = curHp / maxHp;
        if(isDead == false)
            sr.flipX= (playerManagement.curPlayChar.transform.position.x - transform.position.x > 0);
    }

    private void Damaged()
    {
        if (curHp <= maxHp*0.15) { 
            isDead = true;
            isFight = false;
            StopAllCoroutines();
            c2d.enabled = false;
            Destroy(spwanPos.gameObject);
            hpUI.SetActive(false);
        }
        playerManagement.FightBool();
        gameManager.ComboCountUp();
    }
    public void useSkill()
    {
        if(hpUI.activeSelf ==false) hpUI.SetActive(true);
        if (!isDead) //생존판정
        {
            int skillNumber = UnityEngine.Random.Range(0, 4); //0,1 랜덤 실행
            if (skillNumber == 0)
            {
                StartCoroutine(SkillZero());
            }
            else
            {
                StartCoroutine(skillOne());
            }
        }
    }
    IEnumerator SkillZero()
    {
        isAction = true;
        animator.SetTrigger("SBS1");
        animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Skill1"));
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
        GameObject spwan;
        Vector2 spawnPosA = new Vector2(this.gameObject.transform.position.x - 100, this.transform.position.y + 100);
        spwan = Instantiate(securityA, spawnPosA, Quaternion.identity, spwanPos);
        spwan = Instantiate(securityA, spawnPosA, Quaternion.identity, spwanPos);
        Vector2 spawnPosB = new Vector2(this.gameObject.transform.position.x - 100, this.transform.position.y - 100);
        spwan = Instantiate(securityB, spawnPosB, Quaternion.identity, spwanPos);
        spwan = Instantiate(securityB, spawnPosB, Quaternion.identity, spwanPos);
        yield return new WaitForSecondsRealtime(skillCoolTime);
        yield return new WaitUntil(()=> cameraScript.boundInt==3);//3번맵에 있을 시
        isAction = false;
        useSkill();
    }
    IEnumerator skillOne()
    {
        
        isAction = true;
        animator.SetTrigger("SBSR");
        fireSection.SetActive(true);
        FireSection fs = fireSection.GetComponent<FireSection>();
        fs.sr.color = new Color(1, 0, 0, 0.4f);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Skill2Ready"));
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f);
        animator.SetTrigger("SBSF");
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Skill2Act"));
        GameObject fireSpawn;
        fireSpawn = Instantiate(fireEffect, fireSection.transform.position, Quaternion.identity, fireSection.transform);
        fs.sr.color = new Color(1, 0, 0, 0);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f);
        fireSection.gameObject.SetActive(false);
        yield return new WaitForSecondsRealtime(skillCoolTime);
        yield return new WaitUntil(() => cameraScript.boundInt == 3);//3번맵에 있을 시
        isAction = false;
        useSkill();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SelenaAtk")
        {
            curHp -= Selena.selenaAtkPower + (0.2f * gameManager.comboCnt);// + 콤보데미지
            Damaged();
        }
        if (collision.gameObject.tag == "SelenaSkill")
        {
            curHp -= Selena.selenaAtkPower * 1.5f + (0.2f * gameManager.comboCnt);// + 콤보데미지
            Damaged();
        }
        if (collision.gameObject.tag == "DanielAtk")
        {
            curHp -= Daniel.danielAtkPower + (0.2f * gameManager.comboCnt);// + 콤보데미지
            Damaged();
        }
        if (collision.gameObject.tag == "EMP")
        {
            curHp -= Daniel.danielAtkPower * 1.5f + (0.2f * gameManager.comboCnt);
            Damaged();
        }
        if (collision.gameObject.tag == "Ult")
        {
            curHp -= 50 + (0.2f * gameManager.comboCnt);
            Damaged();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player") {
            StartCoroutine(playerManagement.FlyPlayer(playerManagement.curPlayChar.transform.position.x - transform.position.x > 0));
        }
    }
}

