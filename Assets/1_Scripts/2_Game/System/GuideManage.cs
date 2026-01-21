using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GuideManage : MonoBehaviour
{
    [SerializeField]
    private GameObject[] guideObj;
    public int guideNum;
    public void NextGuide(int guideNumber)
    {
        switch (guideNumber)
        {
            case 0:
                guideObj[0].SetActive(false);
                guideObj[1].SetActive(true);
                break;
            case 1:
                guideObj[2].SetActive(true);
                guideObj[3].SetActive(true);
                break;
            case 2:
                guideObj[4].SetActive(true);
                break;
            case 3:
                guideObj[5].SetActive(true);
                break;
            case 4:
                guideObj[6].SetActive(false);
                break;
            default:
                Debug.LogWarning($"정의되지 않은 가이드 번호: {guideNumber}");
                break;
        }
    }
    public void GuideLoad() {
        for (int i = 0; i <= guideNum; i++)
        {
            NextGuide(i);
        }
    }
}
