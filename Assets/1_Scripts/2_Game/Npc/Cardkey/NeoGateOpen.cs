using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NeoGateOpen : MonoBehaviour
{
    [SerializeField]
    private GameObject cardkey; 
    CardKeyHologram cardKeyHologram;
    Animator animator;
    GuideManage guideManage;
    private bool open;
    private void Start()
    {
        animator = GetComponent<Animator>();
        cardKeyHologram = FindObjectOfType<CardKeyHologram>();
        guideManage= FindObjectOfType<GuideManage>();
    }
    private void Update()
    {
        if (cardKeyHologram != null && cardKeyHologram.cardKeyGuideNum == 5 && open == false && cardkey.activeSelf==false)
        {
            StartCoroutine(GateOpener());
        }
    }
    IEnumerator GateOpener()
    {
        yield return null;//한프레임 쉬어주고
        GameManager.isPause = true;
        Debug.Log("코루틴 진입");
        open = true;
        animator.SetTrigger("Open");
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("NeoGateOpen") && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
        guideManage.guideNum = 3;
        guideManage.NextGuide(3);
        GameManager.isPause=false;
    }
}
