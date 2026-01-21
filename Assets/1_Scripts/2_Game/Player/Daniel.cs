using System.Collections; 
using System.Collections.Generic;
using UnityEngine;

public class Daniel : MonoBehaviour
{
    GameManager manager;
    PlayerManageMent playerManageMent;
    SoundManager soundManager;
    public Animator ani;
    SpriteRenderer sr;
    Collider2D c2d;

    private Coroutine fireCoroutine, boomCoroutine;
    public Transform bulletSpawn;

    [SerializeField]
    private GameObject atkBullet, empBullet;

    [SerializeField]
    private float AtkPower;

    public static float danielAtkPower;
    public bool tickDam = false;
    public bool clone;

    private void Start()
    {
        danielAtkPower = AtkPower;
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        c2d = GetComponent<Collider2D>();
        playerManageMent = GameObject.Find("PlayerManagement").GetComponent<PlayerManageMent>();
        soundManager = FindObjectOfType<SoundManager>();
        manager = FindObjectOfType<GameManager>();
    }
    private void Update()
    {
        danielAtkPower = AtkPower + (0.2f * manager.comboCnt);
        sr.color = clone ? new Color(1, 1, 1, 0.5f) : new Color(1, 1, 1, 1);        
        if (clone == false) MoveAnimator();
        else  c2d.isTrigger = true;
        sr.sortingOrder = clone ? 2 : 6;
        gameObject.layer = clone ? 13 : 12;
        gameObject.tag = (playerManageMent.switching && gameObject.layer == 12) ? "switching" : "Player";
        gameObject.name = clone? "Clone_Daniel" : "Player_Daniel";
    }
    private void MoveAnimator()
    {

        if (playerManageMent.moveDir != Vector3.zero && playerManageMent.isFly == false)
        {
            ani.SetBool("IsMove", true);
        }
        else
        {
            ani.SetBool("IsMove", false);
        }
        if (GameManager.isPause && GameManager.triggerActing == false) ani.SetBool("IsMove", false);
    }
    public IEnumerator DanielSkillAct()
    {
        Vector3 empPos = new Vector3(transform.position.x + (sr.flipX ? 300 : -300),transform.position.y-20,0);
        
        if (playerManageMent.switching)
            ani.Play("Skill", 0, 0f);
        else
            ani.SetTrigger("DoSkill");
        yield return new WaitUntil(() => ani.GetCurrentAnimatorStateInfo(0).IsName("Skill"));
        soundManager.playerEffectSound[4].Play();
        yield return new WaitUntil(() => ani.GetCurrentAnimatorStateInfo(0).normalizedTime >= .6f);
        Instantiate(empBullet, empPos, Quaternion.identity);        
        if (clone) { ani.SetBool("IsMove", false); yield return new WaitForSecondsRealtime(3f); gameObject.SetActive(false); }// 클론 상태일시 움직임 제어 후 3초후 비활성화
        else
            playerManageMent.action = false;
    }
    public IEnumerator DanielAttackAct()
    {
        bulletSpawn.localPosition = new Vector3((sr.flipX ? 75 : -75), -20, 0);
        playerManageMent.action = true;
        soundManager.playerEffectSound[3].Play();
        ani.SetTrigger("DoAtk");
        Instantiate(atkBullet, bulletSpawn.position, Quaternion.identity,bulletSpawn);yield return new WaitForSecondsRealtime(.2f);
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
            playerManageMent.danielHp -= 30;
            playerManageMent.FightBool();
        }
        if (collision.gameObject.tag == "RazerBoom")
        {
            playerManageMent.danielHp -= 50f;
            playerManageMent.FightBool();
        }
        if (collision.gameObject.tag == "Missile")
        {
            playerManageMent.danielHp -= 75f;
            playerManageMent.FightBool();
        }
        if (collision.gameObject.tag == "MBoom")
        {
            if (boomCoroutine != null)
                StopCoroutine(boomCoroutine);
            playerManageMent.FightBool();
            boomCoroutine = StartCoroutine(playerManageMent.BoomPlayer());

        }
    }

    private void OnTriggerStayStay2D(Collider2D collision) {
        if (collision.gameObject.tag == "MBoom" && tickDam == false) {
            playerManageMent.danielHp -= 50f;
            tickDam = true;
            Invoke("alterTick", 0.5f);
        }
    }
    private void alterTick()
    {
        tickDam = false;
    }

   
}
