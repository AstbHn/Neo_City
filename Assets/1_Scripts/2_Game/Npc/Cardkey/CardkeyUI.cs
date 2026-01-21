using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Data.SqlTypes;
using UnityEngine.UIElements.Experimental;

public class CardkeyUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    Cardkey cardkey;
    CardKeyHologram cardKeyHologram;
    private Vector2 defaultPos;
    public bool isDrag,isReadStart,reading,clear;
    private float posY;
    private string defaultString, readingString, fastString, slowString, successString,setString;

    [SerializeField]
    private Text readerText;
    [SerializeField]
    private Image lightImage;
    [SerializeField]
    private Sprite[] lightSprite;

    private void Start()
    {
        defaultString = "N E O 에 승 인 된 카 드 를 읽 혀 주 세 요 . ";
        readingString = "카 드 를 끝 까 지 읽 혀 주 세 요 . ";
        fastString = "너 무 빠 릅 니 다 . 천 천 히 읽 혀 주 세 요 . ";
        slowString = "너 무 느 립 니 다 . 빠 르 게 읽 혀 주 세 요 . ";
        successString = "I D : A L T E R H A C T O R .  환 영 합 니 다 . ";
        setString = defaultString;
        lightImage.sprite = lightSprite[0];
        cardKeyHologram = FindObjectOfType<CardKeyHologram>();
        cardkey = FindObjectOfType<Cardkey>();
        defaultPos = transform.localPosition;
    }
    private void Update()
    {
        if (isDrag) {
            this.transform.position = isReadStart ? new Vector2(Input.mousePosition.x, posY) :  Input.mousePosition;
        }
        if (clear == false) { 
            readerText.text = setString;
        }
    }
    public void setDefault()
    {
        isDrag = false;
        isReadStart = false;
        transform.localPosition = defaultPos;
        transform.localRotation = Quaternion.Euler(0, 0, 90);
    }
    private void setDefaultUI()
    {
        StopAllCoroutines();
        lightImage.sprite = lightSprite[0];
        setString = defaultString;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(clear ==false)
            transform.localPosition = new Vector2(transform.localPosition.x, transform.localPosition.y+60);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (clear == false)
            setDefault();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (clear == false)
        {
            isDrag = true;
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (clear == false)
        {
            if(reading == false)
                setDefaultUI();
            setDefault();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "StartPos") {
            StopAllCoroutines();
            isReadStart = true;
            posY = transform.position.y;
            setString = readingString;
            lightImage.sprite = lightSprite[1];
            reading = false;
            StartCoroutine(Timer());
            Debug.Log("접촉");
        }
        if (collision.gameObject.name == "EndPos") {
            Debug.Log("끝");
            reading = true;
            //
        }
    }
    private IEnumerator Timer() {
        float readTime = 0;
        while (reading==false)
        {
            Debug.Log(readTime);
            yield return new WaitForSeconds(0.1f);
            readTime += 0.1f;
        }
        if (readTime < 1f)
        {
            setString = fastString;
            lightImage.sprite = lightSprite[2];
            setDefault();
            yield return new WaitForSeconds(1f);
            setDefaultUI();
        }
        else if (readTime > 4f)
        {
            setString = slowString;
            lightImage.sprite = lightSprite[2];
            setDefault();
            yield return new WaitForSeconds(1f);
            setDefaultUI();
        }
        else {
            clear = true;
            setDefault();
            readerText.text = successString;
            cardKeyHologram.cardKeyGuideNum = 5;
            lightImage.sprite = lightSprite[0];
            yield return new WaitForSeconds(3f);
            cardkey.PanelOff();
        }
    }
}
