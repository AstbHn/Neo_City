using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class MainSystemScript : MonoBehaviour
{
    [SerializeField]
    private Image startFade;
    public void NewGame()
    {
        if (PlayerPrefs.HasKey("LastLoadSlot")) PlayerPrefs.DeleteKey("LastLoadSlot");
        StartCoroutine(FadeOut());
    }
    IEnumerator FadeOut()
    {
        startFade.gameObject.SetActive(true);
        Color a = startFade.color;
        while (a.a < 1f)
        { // 페이드 인
            a.a += 0.1f;
            startFade.color = a;
            yield return new WaitForSeconds(0.05f);
        } StartTrigger.newGame = true;
        SceneManager.LoadScene("1_Game");
    }
}
