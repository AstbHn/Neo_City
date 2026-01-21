using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Runtime.InteropServices;

public class GameManager : MonoBehaviour
{
    PlayerManageMent player;
    CrossGateHologram crossGate;
    CardKeyHologram cardKey;
    [SerializeField]
    private GameObject memorycardShow;
    [SerializeField]
    private Image cardKeyImage;
    [SerializeField]
    private Text memorycardText,comboText;

    public static bool isPause;
    public static bool triggerActing;

    public bool clearSemi;
    public int memoryCardCnt;
    public int comboCnt;
    public bool neoCardKey;

    private void Start()
    {
        player =FindObjectOfType<PlayerManageMent>();
        crossGate = FindObjectOfType<CrossGateHologram>();
        cardKey = FindObjectOfType<CardKeyHologram>();
    }

    private void Update()
    {
        memorycardShow.SetActive(crossGate.crossGateGuideNum == 2);
        if (memorycardShow.activeSelf)
            memorycardText.text = $" X {memoryCardCnt}";
        cardKeyImage.gameObject.SetActive(cardKey.cardKeyGuideNum >=2 && cardKey.cardKeyGuideNum<=4);
        if (cardKeyImage.gameObject.activeSelf)
            cardKeyImage.color = (cardKey.cardKeyGuideNum ==2) ? Color.gray : Color.white;
    }

    public void ComboCountUp() {
        comboText.gameObject.SetActive(false);
        comboText.gameObject.SetActive(true);
        CancelInvoke();
        player.FightBool();
        comboCnt++;
        if (player.ultFilled.fillAmount > 0)
        {
            player.ultFilled.fillAmount -= 0.01f;
        }
        comboText.text = $"Combo : {comboCnt}";
        Invoke("EndFight",5f);
    }

    public void EndFight() {
        player.OverFight();
        comboCnt = 0;
        comboText.gameObject.SetActive(false);
    }
}
