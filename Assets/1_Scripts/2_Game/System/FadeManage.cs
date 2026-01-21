using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Unity.Collections;

public class FadeManage : MonoBehaviour
{
    public PotalScript potalScript;
    StartTrigger startTrigger;
    CameraScript camera;
    [SerializeField]
    private Sprite[] mapCutSprite;
    [SerializeField]
    private Image fadePanel, fadeImage,loadingLogo1,lodingLogo2,image;
    [SerializeField]
    private Text nameTagText, knowText, loadingText;
    private string nameTagString;
    private string tipTagString;
    private string knowTagString;

    private void Start()
    {
        startTrigger =FindObjectOfType<StartTrigger>();
        camera = FindObjectOfType<CameraScript>();
        potalScript = FindObjectOfType<PotalScript>();
        StartCoroutine(Delay());
    }
    private void SetLoadingPage() {
        int randomKnow = UnityEngine.Random.Range(0, 6);
        fadeImage.sprite = mapCutSprite[camera.boundInt];
        switch (camera.boundInt) {
            case 0:
                nameTagString = "빈민가";
                break;
            case 1:
                nameTagString = "사이태크브릿지";
                break;
            case 2:
                nameTagString = "번화가";
                break;
            case 3:
                nameTagString = "네오회사";
                break;
            case 4:
                nameTagString = "네트워크실";
                break;
        }
        
        switch (randomKnow)
        {
            case 0:
                knowTagString = "셀레나는 다니엘보다 씩씩합니다.";
                break;
            case 1:
                knowTagString = "알테르의 나이는 32살입니다.";
                break;
            case 2:
                knowTagString = "다니엘은 보이는 것과 다르게 애교쟁이입니다.(더러워)";
                break;
            case 3:
                knowTagString = "다니엘의 옷은 셀레나가 코디한 옷입니다.";
                break;
            case 4:
                knowTagString = "쌍둥이들은 파인애플피자를 좋아합니다.";
                break;
            case 5:
                knowTagString = "알테르는 민트초코를 좋아합니다.";
                break;
            default:
                knowTagString = "아라하시 타비는 귀엽다는 사실";
                break;
        }
        nameTagText.text = nameTagString;
        knowText.text = "Tmi : " + knowTagString;
    }
    public IEnumerator Delay() {
        yield return null;
            StartCoroutine(FadeIn());
        image.gameObject.SetActive(false);
    }
    public IEnumerator FadeIn() {
        GameManager.isPause = true;
        fadePanel.gameObject.SetActive(true);
        SetLoadingPage();
        Color a = fadePanel.color;
        while (a.a < 1f)
        { // 페이드 인
            a.a += 0.1f;
            loadingLogo1.color = a;
            lodingLogo2.color = a;
            loadingText.color = a;
            knowText.color = a;
            fadeImage.color = a;
            fadePanel.color = a;
            nameTagText.color = a;
            yield return new WaitForSeconds(0.05f);
        }
        if(potalScript == null) potalScript = FindObjectOfType<PotalScript>();
        if (potalScript.isMove==false)
            StartCoroutine(FadeOut());
    }
    public IEnumerator FadeOut()
    {
        if (StartTrigger.newGame == false) startTrigger.gameObject.SetActive(false);
        float randomTime = UnityEngine.Random.Range(1, 4);
        yield return new WaitForSeconds(randomTime);
        Color a = fadePanel.color;
        while (a.a > 0f)
        { // 페이드 아웃
            a.a -= 0.1f;
            loadingLogo1.color = a;
            lodingLogo2.color = a;
            loadingText.color = a;
            knowText.color = a;
            fadeImage.color = a;
            fadePanel.color = a;
            nameTagText.color = a;
            yield return new WaitForSeconds(0.05f);
        }
        if(potalScript != null) potalScript = null;
        fadePanel.gameObject.SetActive(false);         
        GameManager.isPause = false;
        if (StartTrigger.newGame) startTrigger.StartMentAct();
    }
}
