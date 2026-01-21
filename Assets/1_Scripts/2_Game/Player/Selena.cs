using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Selena : MonoBehaviour
{
    GameManager manager;
    PlayerManageMent playerManageMent;
    SoundManager soundManager;
    public Animator ani;
    SpriteRenderer sr;
    Collider2D c2d;

    private Coroutine fireCoroutine, boomCoroutine;

    [SerializeField]
    private GameObject selenaAtk;

    [SerializeField]
    private float AtkPower;
    public static float selenaAtkPower;

    private bool selenaSkillMovement;

    public bool clone;

    public bool tickDam = false;

    private void Start()
    {
        selenaAtkPower = AtkPower;
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        c2d = GetComponent<Collider2D>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        soundManager = FindObjectOfType<SoundManager>();
        manager = FindObjectOfType<GameManager>();
    }
    private void Update()
    {
        selenaAtkPower = AtkPower+(0.2f * manager.comboCnt);
        sr.color = clone ? new Color(1, 1, 1, 0.5f) : new Color(1, 1, 1, 1);
        if (clone == false) MoveAnimator();
        else if (clone && selenaSkillMovement == false)  c2d.isTrigger = true;
        if(selenaSkillMovement) transform.position += (sr.flipX ? (playerManageMent.detactWall[3] ? Vector3.zero : Vector3.right ):(playerManageMent.detactWall[2] ? Vector3.zero: Vector3.left))* 1.3f * 750 * 1.5f * Time.deltaTime;
        sr.sortingOrder = clone ? 2 : 6;
        gameObject.layer = clone ? 13 : 12;
        gameObject.tag = (playerManageMent.switching && gameObject.layer == 12) ? "switching" : selenaSkillMovement ? "SelenaSkill" : (clone ? "Clone" : "Player");
//        gameObject.tag = selenaSkillMovement ? "SelenaSkill" : (clone ? "Clone": "Player");
        gameObject.name = clone? "Clone_Selena": "Player_Selena";
    }
    private void MoveAnimator() {

        if (playerManageMent.moveDir != Vector3.zero && playerManageMent.isFly==false)
        {
            ani.SetBool("IsMove", true);
        }
        else
        {
            ani.SetBool("IsMove", false);
        }
        if(GameManager.isPause && GameManager.triggerActing ==false) ani.SetBool("IsMove", false);
        else if(GameManager.triggerActing) ani.SetBool("IsMove", true);
    }
    public IEnumerator SelenaSkillAct()
    {
        soundManager.playerEffectSound[1].Play();
        c2d.isTrigger = true;
        selenaSkillMovement = true;
        ani.Play("Skill", 0, 0f);
        yield return new WaitUntil(() => ani.GetCurrentAnimatorStateInfo(0).IsName("Skill")&& ani.GetCurrentAnimatorStateInfo(0).normalizedTime >= .6f);
        if (clone) { ani.SetBool("IsMove", false); selenaSkillMovement = false;yield return new WaitForSecondsRealtime(3f); gameObject.SetActive(false); }// 클론 상태일시 움직임 제어 후 3초후 비활성화
        else {selenaSkillMovement = false; c2d.isTrigger = false; yield return null; playerManageMent.action = false; }
    }
    public IEnumerator SelenaAttackAct() {
        selenaAtk.SetActive(false);
        soundManager.playerEffectSound[0].Play();
        ani.Play("Attack", 0, 0f);
        //ani.SetTrigger("DoAtk");
        selenaAtk.SetActive(true);
        selenaAtk.transform.localPosition = new Vector3(sr.flipX ? 80 : -80, 0, 0);
        yield return new WaitForSecondsRealtime(.1f);
        selenaAtk.SetActive(false);
        playerManageMent.action = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SemiFire")
        {
            if (fireCoroutine != null)
                StopCoroutine(fireCoroutine);
            playerManageMent.FightBool();
            fireCoroutine = StartCoroutine(playerManageMent.FirePlayer());
        }
        if (collision.gameObject.tag == "Razer")
        {
            playerManageMent.selenaHp -= 30;
            playerManageMent.FightBool();
        }
        if (collision.gameObject.tag == "RazerBoom")
        {
            playerManageMent.selenaHp -= 50f;
            playerManageMent.FightBool();
        }
        if (collision.gameObject.tag == "Missile")
        {
                playerManageMent.selenaHp -= 75f;
            playerManageMent.FightBool();
        }
        if (collision.gameObject.tag == "MBoom")
        {
            if (boomCoroutine != null)
                StopCoroutine(boomCoroutine);
            playerManageMent.selenaHp -= 50f;
            playerManageMent.FightBool();
            boomCoroutine = StartCoroutine(playerManageMent.BoomPlayer());

        }
    }

    private void OnTriggerStayStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "MBoom" && tickDam == false)
        {
            tickDam = true;
            Invoke("alterTick",0.5f);
            
        }
    }

    private void alterTick()
    {
        tickDam = false;
    }
}
