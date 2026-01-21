using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngineInternal;

public class SecurityBotA : MonoBehaviour
{
    GameManager gameManager;
    PlayerManageMent player;
    SpriteRenderer sr;
    Animator ani;
    Collider2D c2d;
    CrossGateHologram crossGate;

    [SerializeField]
    private LayerMask playerLayer;
    [SerializeField]
    private LayerMask[] wallLayer;

    [SerializeField]
    private Vector3 moveDirX, moveDirY;

    [SerializeField]
    private Slider Hpbar;

    public static float alphaAtkPower;

    [SerializeField]
    private float curHp,maxHp,atkPower, healAmount;
    [SerializeField]
    private float detactRange, wallDetactRange;
    private float knockbackRange;

    [SerializeField]
    private bool alterBot, isDetact,isDead;
    [SerializeField]
    private bool[] detactWalls;//상하좌우
    private bool damageCool,stun,hit,randomThink;
    private void Start()
    {
        crossGate = FindObjectOfType<CrossGateHologram>();
        gameManager = FindObjectOfType<GameManager>();
        player = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        sr = GetComponent<SpriteRenderer>();
        c2d = GetComponent<Collider2D>();
        ani = GetComponent<Animator>();
        if (alterBot) maxHp = 990313;
        curHp = maxHp;
        MoveDirThink();
    }

    private void Update()
    {
        HpFilled();
        if (isDead==false && GameManager.isPause == false)
        {
            rendererManage();
            if (alterBot == false)
            {
                Knockback();
                ChasePlayer();
                moveBot();
                DetactPlayer();
            }
        }
    }
    private void MoveDirThink()
    {
        moveDirX = Vector3.zero;
        moveDirY = Vector3.zero;
        randomThink = true;
        int randomDirX = UnityEngine.Random.Range(0,3);
        int randomDiry = UnityEngine.Random.Range(0,3);//0,1,2
        switch (randomDirX) { 
        case 0:
                moveDirX = Vector3.right;
                break;
            case 1:
                moveDirX = Vector3.left;
                break;
            case 2: 
                moveDirX = Vector3.zero;
                break;

        }
        switch (randomDiry)
        {
            case 0:
                moveDirY = Vector3.up;
                break;
            case 1:
                moveDirY = Vector3.down;
                break;
            case 2:
                moveDirY = Vector3.zero;
                break;

        }
        Invoke("MoveDirThink",1f);
    }


    private void moveBot()
    {
        if (detactWalls[0] && moveDirY == Vector3.up) {
            moveDirY = Vector3.zero;
        }
        if (detactWalls[1] && moveDirY == Vector3.down)
        {
            moveDirY = Vector3.zero;
        }
        if (detactWalls[2] && moveDirX == Vector3.left)
        {
            moveDirX = Vector3.zero;
        }
        if (detactWalls[3] && moveDirX == Vector3.right)
        {
            moveDirX = Vector3.zero;
        }
        if (hit == false && stun ==false)
            transform.position += (moveDirX+moveDirY).normalized * 750 * Time.deltaTime;
    }

    private void ChasePlayer()
    {
        if (isDetact) {
            CancelInvoke("MoveDirThink");
            randomThink = false;
            Vector3 playerPos = player.curPlayChar.transform.position;
            Vector3 botPos = transform.position;
            moveDirX = (playerPos.x - botPos.x) > 0 ? Vector3.right : Vector3.left;
            moveDirY = (playerPos.y - botPos.y) > 15 ? Vector3.up : (playerPos.y - botPos.y) < -15 ? Vector3.down : Vector3.zero;
        }
        else
            if (randomThink == false) {
                MoveDirThink();
            }
    }
    

    private void rendererManage()
    {
        sr.flipX = moveDirX == Vector3.right ? true : false;
    }//현 플레이어 위치에 따른 filp방향 정하기

    private void Knockback()
    {
        if (hit) {
            transform.position += ((player.curPlayChar.transform.position.x - transform.position.x) > 0 ? Vector3.left : Vector3.right) * knockbackRange * Time.deltaTime;
        }
    }//피격시 넉백

    private void HpFilled()
    {
        Hpbar.value = curHp / maxHp;
    }

    //움직임 관련 코드추가
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SelenaAtk")
        {
            curHp -= Selena.selenaAtkPower + (0.2f * gameManager.comboCnt);// + 콤보데미지            
            KnockbackRangeSet(1000);
            Damaged();
        }
        if (collision.gameObject.tag == "SelenaSkill") {
            curHp -= Selena.selenaAtkPower * 1.5f + (0.2f * gameManager.comboCnt); ;// + 콤보데미지
            KnockbackRangeSet(1000);
            Damaged();
        }
        if (collision.gameObject.tag == "DanielAtk")
        {
            curHp -= Daniel.danielAtkPower + (0.2f * gameManager.comboCnt); ;// + 콤보데미지            
            KnockbackRangeSet(750);
            Damaged();
        }
        if (collision.gameObject.tag == "EMP") {
            stun = true;
            KnockbackRangeSet(0);
            ani.SetTrigger("DoDamaged");
            ani.SetBool("IsDead", true);
            Invoke("StunOver", 1f);
            player.FightBool();
        }
        if (collision.gameObject.tag == "Ult")
        {
            curHp -= 50 + (0.2f * gameManager.comboCnt);
            Damaged();
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (GameManager.isPause == false)
        {
            if (collision.gameObject.tag == "Player" && alterBot == false && player.hited == false)
            {
                if (player.isTag)
                    player.danielHp -= atkPower;
                else
                    player.selenaHp -= atkPower;
                player.HitPlayer();
                player.FightBool();
                KnockbackRangeSet(750);
                hit = true;
                Invoke("KnockbackOver", .5f);
            }
        }
    }
    private void KnockbackRangeSet(float a) {
        knockbackRange = a;
    }
    private void StunOver() {
        stun = false;
        ani.SetBool("IsDead", false);
    }
    private void KnockbackOver() {
        hit = false;
        moveDirX = Vector3.zero;
        moveDirY = Vector3.zero;
    }
    private void DelObj() {
        Destroy(this.gameObject);
    }
    private void Damaged()
    {
        ani.Play("Damaged",0,0f);
        player.FightBool();
        if(alterBot ==false)
            gameManager.ComboCountUp();
        if (curHp <= 0)
        {
            CancelInvoke();
            DropItem();
            isDead = true;
            ani.SetBool("IsDead", true);
            c2d.enabled = false;
            sr.color = new Color(1, 1, 1, 0.5f);
            Invoke("DelObj", 2f);
        }
        else {
            hit = true;
            Invoke("KnockbackOver", .1f);
        }

    }
    private void DetactPlayer()
    {
        isDetact = Physics2D.OverlapCircle(transform.position, detactRange, playerLayer);
        detactWalls[0] = Physics2D.OverlapCircle(transform.position, wallDetactRange, wallLayer[0]);
        detactWalls[1] = Physics2D.OverlapCircle(transform.position, wallDetactRange, wallLayer[1]);
        detactWalls[2] = Physics2D.OverlapCircle(transform.position, wallDetactRange, wallLayer[2]);
        detactWalls[3] = Physics2D.OverlapCircle(transform.position, wallDetactRange, wallLayer[3]);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detactRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, wallDetactRange);
    }
    private void DropItem() {
        int randomItem = UnityEngine.Random.Range(0,10); // 0~9
        if (randomItem == 0)
            return;
        else {
            if (randomItem <= 7 && crossGate.crossGateGuideNum ==2)
                gameManager.memoryCardCnt++;
            if (randomItem >= 6) {
                player.selenaHp += healAmount;
                player.danielHp += healAmount;
            }
        }
    }
}
