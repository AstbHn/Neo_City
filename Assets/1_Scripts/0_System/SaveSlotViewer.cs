using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class SaveSlotViewer : MonoBehaviour
{
    [SerializeField] private int slotIndex = 0;
    [SerializeField] private Text slotText;
    [SerializeField] private GameObject confirmPopup; // 삭제 확인창
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private Button delButton;
    [SerializeField] private bool delShow;            // 외부에서 삭제 모드 토글용

    private Button continueButton;
    private string savePath; // 항상 DataManager의 GetSavePath를 우선 사용

    private static readonly string[] MAP_NAMES = {
        "빈민가", "사이태크브릿지", "번화가", "네오회사", "네트워크실"
    };

    private void Awake()
    {
        continueButton = GetComponent<Button>();
        if (confirmPopup != null) confirmPopup.SetActive(false);
    }

    private void OnEnable()
    {
        ResolvePath();   // 씬 재진입/인스턴스 생성 순서 대비
        RefreshSlotText();
    }

    private void Start()
    {
        ResolvePath();
        RefreshSlotText();
    }

    private void ResolvePath()
    {
        if (DataManager.Instance != null)
        {
            savePath = DataManager.Instance.GetSavePath(slotIndex);
        }
        else
        {
            savePath = Path.Combine(Application.persistentDataPath, $"saveSlot_{slotIndex}.json");
        }
    }

    public void RefreshSlotText()
    {
        // 경로 재확인(씬 전환 직후 등)
        ResolvePath();

        bool exists = File.Exists(savePath);
        if (!exists)
        {
            if (slotText != null)
                slotText.text = $"Slot {slotIndex + 1}: 저장 파일 없음";

            if (continueButton != null) continueButton.interactable = false;
            if (delButton != null) delButton.interactable = false;
            return;
        }
        SaveData data = null;
        try
        {
            string json = File.ReadAllText(savePath);
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[SSV] 저장파일 읽기 실패(slot {slotIndex}): {ex.Message}");
        }

        string mapString = "-";
        if (data != null)
        {
            int idx = Mathf.Clamp(data.cameraBound, 0, MAP_NAMES.Length - 1);
            mapString = MAP_NAMES[idx];
            if (slotText != null)
                slotText.text = $"맵: {mapString} | {data.saveTime}";
        }
        else
        {
            if (slotText != null)
                slotText.text = $"Slot {slotIndex + 1}: 파일 손상(재저장 필요)";
        }

        if (continueButton != null)
            continueButton.interactable = (data != null) && !delShow;

        if (delButton != null)
            delButton.interactable = (data != null);
    }
    public void SetSlotIndex(int newIndex)
    {
        slotIndex = newIndex;
        ResolvePath();
        RefreshSlotText();
    }

    public void OnClickDeleteRequest()
    {
        if (confirmPopup == null || yesButton == null || noButton == null)
            return;

        confirmPopup.SetActive(true);

        yesButton.onClick.RemoveAllListeners();
        noButton.onClick.RemoveAllListeners();

        yesButton.onClick.AddListener(() =>
        {
            DeleteSave();
            confirmPopup.SetActive(false);
        });

        noButton.onClick.AddListener(() =>
        {
            confirmPopup.SetActive(false);
        });
    }

    private void DeleteSave()
    {
        ResolvePath();

        if (File.Exists(savePath))
        {
            try
            {
                File.Delete(savePath);
                Debug.Log($"[SSV] 슬롯 {slotIndex} 삭제 완료: {savePath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SSV] 삭제 실패(slot {slotIndex}): {ex.Message}");
            }
        }
        RefreshSlotText();
    }
}
