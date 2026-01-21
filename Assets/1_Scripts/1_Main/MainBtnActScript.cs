using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class MainBtnActScript : MonoBehaviour
{
    SettingDataManager settingDataManager;
    MainSystemScript mainSystem;
    [SerializeField]
    private GameObject supportPanel;
    public GameObject[] panelZip; //0종료확인, 1삭제확인, 2데이터삭제, 3이어하기, 4설정, 5시작, 6업적 | 역순 배치 이유 => foreach문 돌릴때 안귀찮을라고 걍 배치를 역순으로 함
//======================================================================================================================================================================
    private void Start()
    {
        ScriptComponent();
    }
    private void ScriptComponent() {
        mainSystem = GetComponent<MainSystemScript>();
        settingDataManager = FindAnyObjectByType<SettingDataManager>();
    }//스크립트 받기
    public void ClosePanel() {
        foreach (GameObject panel in panelZip) {
            if (panel.activeSelf) {
                panel.SetActive(false);
                break;
            }
        }
        if (panelZip[4].activeSelf == false && panelZip[5].activeSelf == false && panelZip[6].activeSelf == false) {
            supportPanel.SetActive(false);
        }
    }//현재 떠있는 판넬 닫기
    public void StartPanelOn() {
        if (settingDataManager == null) settingDataManager = FindAnyObjectByType<SettingDataManager>();
        settingDataManager.FilePathSetting();
        settingDataManager.SavingData();
        SupportPanelOn();
        panelZip[5].SetActive(true);
    } //시작버튼
    public void NewGame() {
        mainSystem.NewGame();
    }//시작 => 새로 시작 버튼
    public void ContinuePanelOn()
    {
        panelZip[3].SetActive(true);
    }//시작 => 이어하기 버튼
    public void SettingPanelOn()
    {
        SupportPanelOn();
        panelZip[4].SetActive(true);
    }//설정버튼
    public void DeletePanelOn()
    {
        panelZip[2].SetActive(true);
    }//설정 => 데이터 삭제 버튼
    public void AchievementPanelOn() {
        SupportPanelOn();
        panelZip[6].SetActive(true);
    }//업적 버튼
    private void SupportPanelOn() {
        supportPanel.SetActive(true);
    }//반투명 판넬 켜기 => 반복되는 코드
    public void QuitPanelOn() {
        SupportPanelOn();
        if (settingDataManager == null) settingDataManager = FindAnyObjectByType<SettingDataManager>();
        settingDataManager.FilePathSetting();
        settingDataManager.SavingData();
        panelZip[0].SetActive(true);
    }
    public void QuitYes() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
    public void QuitYNo()
    {
        ClosePanel();
    }
}
