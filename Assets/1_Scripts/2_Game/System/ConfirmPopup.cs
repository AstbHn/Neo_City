using UnityEngine;
using UnityEngine.UI;
using System;

public class ConfirmPopup : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text messageText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private Action onConfirm;

    public void Show(string message, Action confirmCallback)
    {
        messageText.text = message;
        panel.SetActive(true);
        onConfirm = confirmCallback;

        yesButton.onClick.RemoveAllListeners();
        noButton.onClick.RemoveAllListeners();

        yesButton.onClick.AddListener(() => {
            onConfirm?.Invoke();
            Close();
        });

        noButton.onClick.AddListener(Close);
    }

    public void Close()
    {
        panel.SetActive(false);
    }
}
