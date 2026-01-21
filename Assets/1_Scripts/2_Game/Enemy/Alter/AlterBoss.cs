using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AlterBoss : MonoBehaviour
{
    GameManager gameManager;
    Animator animator;
    PlayerManageMent playerManagement;
    SpriteRenderer sr;
    EndTrigger endTrigger;
    [SerializeField]
    private Image bossIcon,hpBar;
    [SerializeField]
    private Sprite bossSprite;
    [SerializeField] 
    private Vector2 minRange;
    [SerializeField] 
    private Vector2 maxRange;
    [SerializeField]
    private float maxHp,curHp;
    [SerializeField]
    private GameObject[] fireSection,razerSection;
    [SerializeField]
    private GameObject Missile,bossUI;
    private bool pageChange,pageEnd;
    private bool charging;
    private bool isDead;
    private Coroutine pageEndCoroutine;
    public bool noKiosk;
    public bool skillReady =true;

    [SerializeField]
    private Transform prefabTrans;

    private void Start()
    {
        curHp = maxHp;
        gameManager =  FindObjectOfType<GameManager>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        playerManagement = FindObjectOfType<PlayerManageMent>();
        endTrigger =FindObjectOfType<EndTrigger>();
    }
    public void Update()
    {
        if (isDead == false && noKiosk)
        {
            bossIcon.sprite = bossSprite;
            hpBar.fillAmount = curHp / maxHp;
        }        
        if (curHp <= 200 &&pageEnd == false) {
            
            if (pageEndCoroutine != null)   StopCoroutine(pageEndCoroutine);
            StartCoroutine(PageChange());
        }
        if (curHp <= 0 && isDead == false) { 
            //최종 트리거 온
            StopAllCoroutines();
            isDead = true;
            bossUI.SetActive(false);
            StartCoroutine(endTrigger.Escape());
        }
    }
    public void UseSkillPage() {
        if(noKiosk == false) noKiosk=true;
        if(bossUI.activeSelf==false)
            bossUI.SetActive(true);
        if (isDead == false)
        {
            if (pageChange == false)
            {
                pageEndCoroutine = StartCoroutine(SkillOne());
            }
            else
            {
                int skillNum = UnityEngine.Random.Range(0, 2);
                StartCoroutine(skillNum == 0 ? SkillThree() : SkillFour());
            }

        }
    }

    IEnumerator SkillOne() {
        skillReady = false;
        animator.SetTrigger("SkillOne");
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("SkillOne") && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .6f);
        int sectionNum = UnityEngine.Random.Range(0, 2);
        Instantiate(fireSection[sectionNum], prefabTrans);
        yield return new WaitUntil(() => skillReady);
        yield return new WaitForSecondsRealtime(2.5f);
        UseSkillPage();
    }
    IEnumerator SkillThree()
    {
        animator.SetTrigger("SkillThree");
        int sectionNum = UnityEngine.Random.Range(0, 3);
        Instantiate(razerSection[sectionNum], prefabTrans);
        /*razerSection[sectionNum].SetActive(true);*/
        yield return new WaitForSecondsRealtime(2.5f);
        UseSkillPage();
    }
    IEnumerator SkillFour()
    {
        animator.SetTrigger("SkillOne");
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("SkillOne") && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .6f);
        for (int cnt=0; cnt < 15; cnt++)
        {
            float randX = Random.Range(minRange.x, maxRange.x);
            float randY = Random.Range(minRange.y, maxRange.y);
            Vector3 randomPos = new Vector3(randX, randY, 0f);
            Instantiate(Missile, randomPos, Quaternion.identity);
            yield return null;
        }
        yield return new WaitForSecondsRealtime(2.5f);
        UseSkillPage();
    }

    IEnumerator PageChange() {
        GameManager.isPause = true;
        pageEnd = true;
        pageChange = true;
        charging = true;
        animator.SetTrigger("SkillTwo");
        while (curHp <= maxHp){ 
            curHp+=5;
            yield return null;
        }
        charging = false;
        UseSkillPage();
        GameManager.isPause=false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (charging == false)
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
    }

    private void Damaged()
    {
        playerManagement.FightBool();
        gameManager.ComboCountUp();
    }
}
