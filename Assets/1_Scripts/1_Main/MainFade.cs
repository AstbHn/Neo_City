using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainFade : MonoBehaviour
{
    SoundManager soundManager;
    [SerializeField]
    private Text fadeText;
    [SerializeField]
    private Image fadeImage;
    [SerializeField]
    private Image logoImage;
    [SerializeField]
    private string teamName, gameName;

    private void Start()
    {
        if(fadeImage.gameObject.activeSelf)
            StartCoroutine(FadeOut());
        soundManager = FindObjectOfType<SoundManager>();
    }
    IEnumerator FadeOut()
    {
        yield return new WaitForSecondsRealtime(.8f);
        Color logo = logoImage.color;
        while (logo.a < 1f)
        { // 페이드 인
            logo.a += 0.01f;
            logoImage.color = logo;
            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSecondsRealtime(1f);
        while (logo.a > 0f)
        { // 페이드 아웃
            logo.a -= 0.1f;
            logoImage.color = logo;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        fadeText.text = "";
        foreach (char c in teamName)
        {
            fadeText.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        string curText = fadeText.text;
        for (int i = curText.Length; i > 0; i--)
        {
            fadeText.text = curText.Substring(0, i - 1);
            yield return new WaitForSecondsRealtime(.03f);
        }
        yield return new WaitForSecondsRealtime(1f);
        fadeText.text = "";
        foreach (char c in gameName)
        {
            fadeText.text += c;
            yield return new WaitForSecondsRealtime(.05f);
        }
        yield return new WaitForSecondsRealtime(1f);
        Color a = fadeImage.color;
        while (a.a > 0f)
        { // 페이드 아웃
            a.a -= 0.1f;
            fadeImage.color = a;
            fadeText.color = a;
            yield return new WaitForSecondsRealtime(.05f);
        }
        soundManager.bgmMain.Play();
        fadeImage.gameObject.SetActive(false);
    }

}
