using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class catScript : MonoBehaviour
{
    GuideManage guideManage;
    DialogueManager dialogueManager;

    [SerializeField]
    private List<string> nameList, talkList;

    private void Start() {
        dialogueManager = FindObjectOfType<DialogueManager>();
        guideManage = FindObjectOfType<GuideManage>();
    }

}
