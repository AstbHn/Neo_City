using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Escape : MonoBehaviour
{
    MazeScript mazeScript;
    CameraScript cameraScript;
    DialogueManager dialogueManager;
    [SerializeField]
    private List<string> nameList, talkList;
    [SerializeField]
    private GameObject uiWindow;
    private void Start()
    {
        mazeScript= FindObjectOfType<MazeScript>();
        cameraScript = FindObjectOfType<CameraScript>();
        dialogueManager = FindObjectOfType<DialogueManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player") 
        {
            StartCoroutine(mazeTrigger());
        }
    }
    IEnumerator mazeTrigger() {
        dialogueManager.SetDialogueData(nameList, talkList);
        dialogueManager.PanelOn();
        yield return new WaitUntil(() => dialogueManager.dialoguePanel.activeSelf == false);
        uiWindow.SetActive(false);
        cameraScript.boundInt =5;
        cameraScript.setBound();
        mazeScript.mazeActing = true;
    }
}
