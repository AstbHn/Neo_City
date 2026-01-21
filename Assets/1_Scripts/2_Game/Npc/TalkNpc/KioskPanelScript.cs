using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KioskPanelScript : MonoBehaviour
{
    [SerializeField]
    private GameObject saveSlotPanel, kioskPanel;
    public KioskScript kiosk;
    private bool openPanel;

    private void Update()
    {
        if (openPanel) { GameManager.isPause = true; if (Input.GetKeyDown(KeyCode.Escape)) KioskPanelOff();}
    }
    public void KioskPanelOn() {
        if (kiosk != null)
        {
            openPanel = true;
            kioskPanel.SetActive(true);
            GameManager.isPause = true;
        }
    }
    public void KioskPanelOff()
    {
        if (saveSlotPanel.activeSelf)
        {
            saveSlotPanel.SetActive(false);
            return;
        }
        kiosk.isTalk = false;
        openPanel = false;
        kioskPanel.SetActive(false);
        kiosk = null;
        GameManager.isPause= false;
    }
    public void SaveSlotPanelOn()
    {
        saveSlotPanel.SetActive(true);
    }
    public void ReturnToTitle()
    {
        //확인창 추가
        SceneManager.LoadScene("0_Main");
    }
}
