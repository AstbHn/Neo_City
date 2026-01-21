using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathPanel : MonoBehaviour
{
    [SerializeField]
    private Button yesBtn;
    private int slotNum;
    private void Start()
    {
        slotNum = PlayerPrefs.GetInt("LastLoadSlot");
    }
    private void Update()
    {
 
            yesBtn.enabled= PlayerPrefs.HasKey("LastLoadSlot") ? true :false;

    }
    public void ClickYes() {
        SceneManager.LoadScene("1_Game");
        DataManager.Instance.LoadGame(slotNum);
    }
    public void ClickNo() {
        SceneManager.LoadScene("0_Main");
    }
}
