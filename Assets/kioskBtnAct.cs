using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;

public class kioskBtnAct : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Text kioskText;

    [SerializeField]
    private string text;

    void start() {
        kioskText.text = "KIOSK";
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        kioskText.text = text;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        kioskText.text = "KIOSK";
    }
}
