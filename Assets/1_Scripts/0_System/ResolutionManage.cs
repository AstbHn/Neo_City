using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionManage : MonoBehaviour
{
    [SerializeField]
    private Dropdown resolutionDropdown;
    private List<Resolution> customResolutions = new List<Resolution>();

    void Start()
    {
        Screen.fullScreen = true;
        InitCustomResolutionList();
        InitResolutionDropdown();
    }

    void InitCustomResolutionList()
    {
        customResolutions.Clear();
        customResolutions.Add(new Resolution { width = 1280, height = 720 });
        customResolutions.Add(new Resolution { width = 1600, height = 900 });
        customResolutions.Add(new Resolution { width = 1920, height = 1080 });
    }

    void InitResolutionDropdown()
    {
        if (resolutionDropdown == null) return;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentIndex = 0;

        for (int i = 0; i < customResolutions.Count; i++)
        {
            Resolution res = customResolutions[i];
            string option = res.width + " x " + res.height;
            if (i == 2)
                option += "(전체화면)";
            options.Add(option);

            if (res.width == Screen.currentResolution.width &&
                res.height == Screen.currentResolution.height)
            {
                currentIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentIndex;
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    void SetResolution(int index)
    {
        Resolution res = customResolutions[index];
        Screen.SetResolution(res.width, res.height, (res.width == 1920 && res.height == 1080) ? true : false);
        Debug.Log("해상도 변경됨: " + res.width + " x " + res.height);
    }
}



