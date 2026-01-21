using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    EndTrigger endTrigger;
    public GameObject dialoguePanel;
    [SerializeField]
    private GameObject  dialogueTextPanel;

    [SerializeField]
    private Transform charImages;

    [SerializeField]
    private Image selenaChar, danielChar, alterChar, alterHChar;

    [SerializeField]
    private Text nameText, talkText;

    [SerializeField]
    private Outline outline;

    private List<string> nameString, talkString;

    public int dialogueIndex;

    private bool justOpened = false;

    private void Start() {
        endTrigger = FindObjectOfType<EndTrigger>();
    }
    private void Update()
    {
        if (dialoguePanel.activeSelf) {
            if (justOpened)
            {
                justOpened = false;
                return;
            }
            GameManager.isPause = true;
            dialogueAct();
            Output();
        }
    }

    private void Output()
    {
        if (dialogueIndex < nameString.Count && dialogueIndex < talkString.Count)
        {
            nameText.text = nameString[dialogueIndex];
            talkText.text = talkString[dialogueIndex];
        }
            switch (nameText.text)
            {
                case "¼¿·¹³ª":
                    LeftTalk();
                    outline.effectColor = new Color(0, 1, 0, .5f);
                    if (selenaChar.gameObject.activeSelf == false && endTrigger.isClear == false)
                        selenaChar.gameObject.SetActive(true);
                    else
                    {
                        selenaChar.color = Color.white;
                        selenaChar.transform.SetAsLastSibling();
                        if (danielChar.gameObject.activeSelf)
                            danielChar.color = Color.gray;
                        if (alterChar.gameObject.activeSelf)
                            alterChar.color = Color.gray;
                    }
                    break;
                case "´Ù´Ï¿¤":
                    if (endTrigger.isClear == false)
                        LeftTalk();
                    else RightTalk();

                    outline.effectColor = new Color(0, 0, 1, .5f);
                    if (danielChar.gameObject.activeSelf == false && endTrigger.isClear == false)
                        danielChar.gameObject.SetActive(true);
                    else
                    {
                        danielChar.color = Color.white;
                        danielChar.transform.SetAsLastSibling();
                        if (selenaChar.gameObject.activeSelf)
                            selenaChar.color = Color.gray;
                        if (alterChar.gameObject.activeSelf)
                            alterChar.color = Color.gray;
                    }
                    break;
                case "¾ËÅ×¸£":
                    RightTalk();
                    outline.effectColor = new Color(1, 0, 0, .5f);
                    if (alterChar.gameObject.activeSelf == false)
                        alterChar.gameObject.SetActive(true);
                    else
                    {
                        alterChar.color = Color.white;
                        if (selenaChar.gameObject.activeSelf)
                            selenaChar.color = Color.gray;
                        if (danielChar.gameObject.activeSelf)
                            danielChar.color = Color.gray;
                    }
                    break;

                case "¾ËÅ×¸£ ÇíÅÍ":
                    RightTalk();
                    outline.effectColor = new Color(1, 0, 0, .5f);
                    if (alterHChar.gameObject.activeSelf == false)
                    {
                        alterChar.gameObject.SetActive(false);
                        alterHChar.gameObject.SetActive(true);
                    }
                    else
                    {
                        alterHChar.color = Color.white;
                        if (selenaChar.gameObject.activeSelf)
                            selenaChar.color = Color.gray;
                        if (danielChar.gameObject.activeSelf)
                            danielChar.color = Color.gray;
                    }
                    break;

                default:
                    RightTalk();
                    outline.effectColor = Color.magenta;
                    if (selenaChar.gameObject.activeSelf)
                        selenaChar.color = Color.gray;
                    if (danielChar.gameObject.activeSelf)
                        danielChar.color = Color.gray;
                    break;
            }

    }
    private void RightTalk() {
        dialogueTextPanel.transform.localScale = new Vector2(-1,1);
        nameText.alignment = TextAnchor.MiddleRight;
    }
    private void LeftTalk()
    {
        dialogueTextPanel.transform.localScale = new Vector2(1, 1);
        nameText.alignment = TextAnchor.MiddleLeft;
    }
    public void SetDialogueData(List<string> names, List<string> talks) {
        nameString = new List<string>(names);
        talkString = new List<string>(talks);
    }
    public void PanelOn() {
        dialoguePanel.SetActive(true);
        dialogueIndex = 0;
        justOpened = true;
    }
    private void dialogueAct(){
        if (Input.GetKeyDown(KeyCode.Z)) {
            if (dialogueIndex < talkString.Count - 1)
            {
                dialogueIndex++;
            }
            else {
                nameString.Clear();
                talkString.Clear();
                nameText.text = "";
                talkText.text = "";
                foreach (Transform child in charImages)
                {
                    child.gameObject.SetActive(false);
                }
                dialoguePanel.SetActive(false);
                dialogueIndex = 0;
                Invoke("PauseDelay", .2f);
                return;
            }
        }
    }

    private void PauseDelay() {

        GameManager.isPause = false;
    }
}
