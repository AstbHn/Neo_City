using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CmdManageScript : MonoBehaviour
{
    ComputerScript computerScript;
    MonitorManage monitorManage;
    [SerializeField] 
    private InputField inputField;
    [SerializeField] 
    private string correctAnswer, correctAnswer1, correctAnswer2;

    private void Start()
    {
        computerScript =FindObjectOfType<ComputerScript>();
        monitorManage =FindObjectOfType<MonitorManage>();
        inputField = GetComponent<InputField>();
        inputField.ActivateInputField();
        inputField.onEndEdit.AddListener(CheckAnswer);
    }
    public void SetFocus() {
        inputField.ActivateInputField();
    }
    private void Update()
    {
        // 입력 중 + 엔터 입력되면 체크
        if (inputField.isFocused && Input.GetKeyDown(KeyCode.Return))
        {
            CheckAnswer(inputField.text);
        }
    }
    private void CheckAnswer(string userInput)
    {
        if (userInput.Trim().ToLower() == correctAnswer.ToLower() || userInput.Trim().ToLower() == correctAnswer1.ToLower())
        {
            monitorManage.AlterDataOn();
            computerScript.checkData = true;
        }
        else if (userInput.Trim().ToLower() == correctAnswer2.ToLower()) { 
            monitorManage.LuppyDataOn();
        }
        else
        {
            inputField.ActivateInputField();
        }

        inputField.text = ""; // 다시 포커스 줌
    }
}

