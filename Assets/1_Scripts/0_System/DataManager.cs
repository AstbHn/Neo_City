using System.IO;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public PlayerManageMent playerManagement;
    public GuideManage guideManage;
    public KioskScript kiosk;
    public CameraScript cameraScript;
    public CrossGateHologram crossGateHologram;
    public CrossGatePasswd crossGatePasswd;
    public CardKeyHologram cardKeyHologram;
    public GameManager gameManager;

    private string[] savePaths;   // 0부터 시작하는 슬롯 경로
    public string saveFolder;    // exe 옆 save 폴더

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // === 실행 파일이 있는 빌드 루트 구해서, 그 옆에 save 폴더 만들기 ===
        string root = GetBuildRoot();
        saveFolder = Path.Combine(root, "save");
        EnsureSaveFolder(saveFolder);

        // 슬롯 경로 초기화 (0,1,2...)
        savePaths = new string[3];
        for (int i = 0; i < savePaths.Length; i++)
            savePaths[i] = Path.Combine(saveFolder, $"saveSlot_{i}.json");

        // 디버그용
        Debug.Log($"[DM] Save Root = {root}");
        Debug.Log($"[DM] Save Folder = {saveFolder}");
        DumpSaveFolder();
    }

    private void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryLinkGameSceneObjects();

        if (scene.name == "1_Game" && PlayerPrefs.HasKey("LastLoadSlot"))
        {
            int slot = PlayerPrefs.GetInt("LastLoadSlot");
            LoadGame(slot);
        }
    }

    private void TryLinkGameSceneObjects()
    {
        if (playerManagement == null) playerManagement = FindObjectOfType<PlayerManageMent>();
        if (guideManage == null) guideManage = FindObjectOfType<GuideManage>();
        if (kiosk == null) kiosk = FindObjectOfType<KioskScript>();
        if (cameraScript == null) cameraScript = FindObjectOfType<CameraScript>();
        if (crossGateHologram == null) crossGateHologram = FindObjectOfType<CrossGateHologram>();
        if (crossGatePasswd == null) crossGatePasswd = FindObjectOfType<CrossGatePasswd>();
        if (cardKeyHologram == null) cardKeyHologram = FindObjectOfType<CardKeyHologram>();
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
    }


    private static void EnsureSaveFolder(string folder)
    {
        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
            Debug.Log("save 폴더 생성: " + folder);
        }
    }

    private static string GetBuildRoot()
    {
#if UNITY_STANDALONE_OSX
        var p = Directory.GetParent(Application.dataPath); 
        if (p != null) p = p.Parent;                       
        if (p != null) p = p.Parent;                      
        return p?.FullName ?? Application.persistentDataPath;
#elif UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_EDITOR
        return Directory.GetParent(Application.dataPath)?.FullName ?? Application.persistentDataPath;
#else
        return Application.persistentDataPath;
#endif
    }

    public string GetSavePath(int slotIndex)
    {
        return Path.Combine(saveFolder, $"saveSlot_{slotIndex}.json");
    }

    public void SaveGame(int slot)
    {
        // 슬롯 0부터 시작
        if (slot < 0 || slot >= savePaths.Length)
        {
            Debug.LogError($"잘못된 슬롯 인덱스: {slot}");
            return;
        }

        if (playerManagement == null || kiosk == null || guideManage == null ||
            cameraScript == null || crossGateHologram == null || crossGatePasswd == null ||
            cardKeyHologram == null || gameManager == null)
        {
            Debug.LogWarning("저장 실패: 대상 컴포넌트 미연결");
            return;
        }

        SaveData data = new SaveData
        {
            selenaHp = playerManagement.selenaHp,
            danielHp = playerManagement.danielHp,
            savePos = kiosk.savePos,
            guideProgress = guideManage.guideNum,
            cameraBound = cameraScript.boundInt,
            saveTime = System.DateTime.Now.ToString("yy-MM-dd HH:mm:ss"),
            foundedPw = crossGatePasswd.foundPw,
            passwdGuide = crossGateHologram.crossGateGuideNum,
            cardkeyGuide = cardKeyHologram.cardKeyGuideNum,
            memorycardCnt = gameManager.memoryCardCnt,
            clearSemi = gameManager.clearSemi
        };

        string path = GetSavePath(slot);
        try
        {
            File.WriteAllText(path, JsonUtility.ToJson(data, true));
            Debug.Log($"슬롯 {slot} 저장 완료 -> {path}");
            DumpSaveFolder();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"저장 오류: {ex.Message}\nPath={path}");
        }
    }

    public void LoadGame(int slot)
    {
        StartCoroutine(LoadDelay(slot));
    }

    IEnumerator LoadDelay(int slot)
    {
        if (slot < 0 || slot >= savePaths.Length)
        {
            Debug.LogError($"잘못된 슬롯 인덱스: {slot}");
            yield break;
        }

        TryLinkGameSceneObjects();
        yield return null; // 씬 오브젝트 초기화 한 틱 대기

        string path = GetSavePath(slot);
        Debug.Log($"[DM] 로드 시도 -> {path}");

        if (!File.Exists(path))
        {
            Debug.LogWarning($"슬롯 {slot}에 저장된 파일이 없습니다.");
            DumpSaveFolder();
            yield break;
        }

        SaveData data = null;
        try
        {
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[DM] 로드 오류: {ex.Message}\nPath={path}");
            yield break;
        }

        if (playerManagement != null)
        {
            playerManagement.selenaHp = data.selenaHp;
            playerManagement.danielHp = data.danielHp;
            playerManagement.curPlayChar.transform.position = data.savePos;
        }
        if (guideManage != null) { guideManage.guideNum = data.guideProgress; guideManage.GuideLoad(); }
        if (cameraScript != null) { cameraScript.boundInt = data.cameraBound; cameraScript.setBound(); }
        if (crossGateHologram != null) { crossGateHologram.crossGateGuideNum = data.passwdGuide; }
        if (crossGatePasswd != null) { crossGatePasswd.foundPw = data.foundedPw; }
        if (cardKeyHologram != null) { cardKeyHologram.cardKeyGuideNum = data.cardkeyGuide; }
        if (gameManager != null) { gameManager.memoryCardCnt = data.memorycardCnt; gameManager.clearSemi = data.clearSemi; }

        Debug.Log($"슬롯 {slot} 로드 완료!");
    }

    public bool HasSave(int slotIndex)
    {
        return File.Exists(GetSavePath(slotIndex));
    }

    private void DumpSaveFolder()
    {
        if (!Directory.Exists(saveFolder))
        {
            Debug.Log("[DM] dump: save 폴더 없음");
            return;
        }
        var files = Directory.GetFiles(saveFolder, "*.json");
        Debug.Log($"dump: {saveFolder} 내부 파일 = {files.Length}");
        foreach (var f in files) Debug.Log(" - " + f);
    }
}
