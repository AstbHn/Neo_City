
using System;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlot : MonoBehaviour
{
    [SerializeField] private int slotIndex;
    [SerializeField] private Text slotText;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private ConfirmPopup confirmPopup;

    private string SavePath => DataManager.Instance.GetSavePath(slotIndex);
    private string mapString;
    private void Start()
    {
        saveButton=gameObject.AddComponent<Button>();
        saveButton.onClick.AddListener(OnSaveClicked);
        deleteButton.onClick.AddListener(OnDeleteClicked);
        RefreshSlot();
    }

    public void RefreshSlot()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            switch (data.cameraBound)
            {
                case 0:
                    mapString = "빈민가";
                    break;
                case 1:
                    mapString = "사이태크브릿지";
                    break;
                case 2:
                    mapString = "번화가";
                    break;
                case 3:
                    mapString = "네오회사";
                    break;
                case 4:
                    mapString = "네트워크실";
                    break;
            }
            slotText.text = "맵: " + mapString + $"|{data.saveTime}";
        }
        else
        {
            slotText.text = $"Slot {slotIndex + 1}: 저장 데이터 없음";
        }
    }

    private void OnSaveClicked()
    {
        if (File.Exists(SavePath))
        {
            confirmPopup.Show("이미 저장된 데이터가 있습니다. 덮어쓸까요?", () => Save());
        }
        else
        {
            Save();
        }
    }

    private void OnDeleteClicked()
    {
        if (File.Exists(SavePath))
        {
            confirmPopup.Show("저장된 데이터를 삭제할까요?", () => Delete());
        }
    }

    private void Save()
    {
        DataManager.Instance.kiosk = GameObject.Find("saveKiosk").GetComponent<KioskScript>();
        DataManager.Instance.SaveGame(slotIndex);
        RefreshSlot();
        Debug.Log($"슬롯 {slotIndex} 저장 완료");
    }

    private void Delete()
    {
        File.Delete(SavePath);
        RefreshSlot();
        Debug.Log($"슬롯 {slotIndex} 삭제 완료");
    }
}
