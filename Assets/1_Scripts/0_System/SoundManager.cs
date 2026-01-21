using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    MainBtnActScript mainBtnScript;
    SettingDataManager settingDataManager;
    [SerializeField]
    private GameObject settingPan;
    [SerializeField]
    private Slider mvSlider, bvSlider, evSlider;
    public float[] volZip;//0: master 1: Bgm 2: Effect
    public AudioSource bgmMain;
    public AudioSource[] playerEffectSound;
    private void Start()
    {        
        settingDataManager = GameObject.Find("SettingData").GetComponent<SettingDataManager>();
    }
    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "0_Main")
        {
            if(mainBtnScript ==null) mainBtnScript = FindObjectOfType<MainBtnActScript>();
            if (settingPan == null) settingPan = mainBtnScript.panelZip[4];
            if (settingPan.activeSelf)
            {
                if (mvSlider == null)
                {
                    GetSliderComponent();
                }
                volZip[0] = mvSlider.value;
                volZip[1] = bvSlider.value;
                volZip[2] = evSlider.value;
            }
        }
        foreach (AudioSource vol in playerEffectSound)
        {
            vol.volume = 1 * volZip[0] * volZip[2];
        }
        bgmMain.volume = 1 * volZip[0] * volZip[1];
    }

    private void GetSliderComponent()
    {
        mvSlider = GameObject.Find("MasterSlider").GetComponent<Slider>();
        bvSlider = GameObject.Find("BGMSlider").GetComponent<Slider>();
        evSlider = GameObject.Find("EffectSlider").GetComponent<Slider>();
        settingDataManager.ReadData();
        settingDataManager.RecallingData();
        mvSlider.value = volZip[0];
        bvSlider.value = volZip[1];
        evSlider.value = volZip[2];
    }
}
