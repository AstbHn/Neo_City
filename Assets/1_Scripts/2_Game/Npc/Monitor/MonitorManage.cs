using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonitorManage : MonoBehaviour
{
    public CmdManageScript cmdManageScript;
    [SerializeField]
    private GameObject cmdPanel, alterData,luppyData;

    private void Update()
    {
        if(cmdManageScript ==null) FindObjectOfType<CmdManageScript>();
        if (Input.GetKeyDown(KeyCode.Escape)) {
            if (alterData.activeSelf) { alterData.SetActive(false); cmdManageScript.SetFocus(); }
            else if (luppyData.activeSelf) { luppyData.SetActive(false); cmdManageScript.SetFocus(); }
            else if (cmdPanel.activeSelf) { cmdPanel.SetActive(false); }
            else { 
                gameObject.SetActive(false);
                GameManager.isPause = false;
            }
        }
    }
    public void CmdPanelOn(){
        cmdPanel.SetActive(true);
    }
    public void AlterDataOn() {
        alterData.SetActive(true);
    }
    public void LuppyDataOn(){ luppyData.SetActive(true); 
    }
}
