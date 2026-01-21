using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadSlotButton : MonoBehaviour
{
    [SerializeField]
    private Image startFade;
    public int slotIndex;

    public void LoadGameFromSlot()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut() {
        startFade.gameObject.SetActive(true);
        Color a = startFade.color;
        while (a.a < 1f)
        { // 페이드 인
            a.a += 0.1f;
            startFade.color = a;
            yield return new WaitForSeconds(0.05f);
        }
        PlayerPrefs.SetInt("LastLoadSlot", slotIndex); // 슬롯 번호 저장
        SceneManager.LoadScene("1_Game");
    }
}
