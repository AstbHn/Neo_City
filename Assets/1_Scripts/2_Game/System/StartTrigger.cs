using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StartTrigger : MonoBehaviour
{
    [SerializeField]
    private FadeManage fadeManage;
    public static bool newGame;
    [SerializeField]
    private Text startText;
    [SerializeField]
    private string[] strings;

    [SerializeField]
    private GameObject clickZ;
    [SerializeField]
    private Image fadeImage;
    private int index;
    private bool isEnd;

    public void StartMentAct() {
        StartCoroutine(StartMent());
    }
    private void Update()
    {
        if (isEnd == true && Input.GetKeyDown(KeyCode.Z))
        {
            StartMentAct();
        }
    }
    public IEnumerator StartMent() {
        GameManager.isPause = true;
        yield return null;
        isEnd = false;
        clickZ.SetActive(false);
        if (index > 0)
            startText.text += "\n\n";
        foreach (char c in strings[index])
        {
            startText.text += c;
            yield return new WaitForSecondsRealtime(.01f);
        }

        if (index >= strings.Length - 1) { StartCoroutine(FadeOut()); }
        else
        {
            isEnd = true;
            clickZ.SetActive(true);
        }
        index++;
    }
    IEnumerator FadeOut() {
        Color a = fadeImage.color;
        Color b = startText.color;
        while (a.a > 0f)
        { // 페이드 아웃
            a.a -= 0.1f;
            b.a -= 0.1f;
            fadeImage.color = a;
            startText.color= b;
            yield return new WaitForSecondsRealtime(.05f);
        }
        newGame = false; GameManager.isPause = false; gameObject.SetActive(false);
    }

}
