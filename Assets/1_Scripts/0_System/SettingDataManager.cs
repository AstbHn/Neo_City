using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class publicData
{
    public float[] soundVol;
}
public class SettingDataManager : MonoBehaviour
{
    SoundManager soundManager;
    private string filePath;
    publicData pd;
    private void Start()
    {
        FilePathSetting();
        ReadData();
    }
    public void FilePathSetting()
    {
        filePath = Path.Combine(Application.persistentDataPath, "SystemData.json");//저장경로설정
    }
    public void SavingData()
    {
        scriptComponent();
        publicData data = new publicData
        {
            soundVol = soundManager.volZip
        };
        string dataStirng = JsonUtility.ToJson(data);//제이슨 형태로 저장
        File.WriteAllText(filePath, dataStirng);
    }
    public void RecallingData()
    {
        pd = ReadData();
        scriptComponent();
        soundManager.volZip = pd.soundVol;
    }
    private void scriptComponent()
    {
        soundManager = FindObjectOfType<SoundManager>();
    }
    public publicData ReadData()
    {
        if (File.Exists(filePath))//저장한 파일이 존재 할 시
        {
            string dataStirng = File.ReadAllText(filePath);//제이슨 파일 읽어오기
            return JsonUtility.FromJson<publicData>(dataStirng);
        }
        else
        {
            Debug.Log("File not found");
            return null; // 파일이 없을 경우 null 반환
        }
    }
}
