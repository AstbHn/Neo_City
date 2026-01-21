using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeypadBtn : MonoBehaviour
{
    CrossGatePasswd passwd;
    Button button;
    [SerializeField]
    private int number;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Insert);
        passwd = FindObjectOfType<CrossGatePasswd>();
        number = int.Parse(gameObject.name);
    }
    public void Insert() { 
        if(passwd.delay==false) passwd.InsertPassword(number);
    }
}
