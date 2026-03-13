using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏核心管理器，负责全局游戏状态、资源管理、场景切换
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("游戏配置")]
    [SerializeField] private string stableDiffusionAPIKey = ""; // Stable Diffusion API密钥
    [SerializeField] private string chatGPTAPIKey = ""; // ChatGPT API密钥
    [SerializeField] private string chatGPTAPIUrl = "https://api.openai.com/v1/chat/completions";

    [Header("游戏状态")]
    public GameData gameData;

    // 事件
    public event Action<int> OnGoldChanged;
    public event Action<Dictionary<string, int>> OnMaterialsChanged;
    public event Action<float> OnSatisfactionChanged;
    public event Action<BuildingStyle> OnBuildingStyleUnlocked;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeGame()
    {
        if (gameData == null)
        {
            gameData = new GameData();
        }
        LoadGameData();
    }

    /// <summary>
    /// 获取金币
    /// </summary>
    public void AddGold(int amount)
    {
        gameData.gold += amount;
        OnGoldChanged?.Invoke(gameData.gold);
        SaveGameData();
    }

    /// <summary>
    /// 消费金币
    /// </summary>
    public bool SpendGold(int amount)
    {
        if (gameData.gold >= amount)
        {
            gameData.gold -= amount;
            OnGoldChanged?.Invoke(gameData.gold);
            SaveGameData();
            return true;
        }
        return false;
    }

    /// <summary>
    /// 获取材料
    /// </summary>
    public void AddMaterial(string materialType, int amount)
    {
        if (!gameData.materials.ContainsKey(materialType))
        {
            gameData.materials[materialType] = 0;
        }
        gameData.materials[materialType] += amount;
        OnMaterialsChanged?.Invoke(gameData.materials);
        SaveGameData();
    }

    /// <summary>
    /// 消费材料
    /// </summary>
    public bool SpendMaterial(string materialType, int amount)
    {
        if (gameData.materials.ContainsKey(materialType) && gameData.materials[materialType] >= amount)
        {
            gameData.materials[materialType] -= amount;
            OnMaterialsChanged?.Invoke(gameData.materials);
            SaveGameData();
            return true;
        }
        return false;
    }

    /// <summary>
    /// 解锁民居风格
    /// </summary>
    public void UnlockBuildingStyle(BuildingStyle style)
    {
        if (!gameData.unlockedStyles.Contains(style))
        {
            gameData.unlockedStyles.Add(style);
            OnBuildingStyleUnlocked?.Invoke(style);
            SaveGameData();
        }
    }

    /// <summary>
    /// 检查是否已解锁
    /// </summary>
    public bool IsStyleUnlocked(BuildingStyle style)
    {
        return gameData.unlockedStyles.Contains(style);
    }

    /// <summary>
    /// 保存游戏数据
    /// </summary>
    public void SaveGameData()
    {
        string json = GameDataSerializer.Serialize(gameData);
        PlayerPrefs.SetString("GameData", json);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 加载游戏数据
    /// </summary>
    public void LoadGameData()
    {
        if (PlayerPrefs.HasKey("GameData"))
        {
            string json = PlayerPrefs.GetString("GameData");
            gameData = GameDataSerializer.Deserialize(json);
        }
        else
        {
            gameData = new GameData();
            // 默认解锁江南水乡
            gameData.unlockedStyles.Add(BuildingStyle.Jiangnan);
            SaveGameData();
        }
    }

    // API密钥获取
    public string GetStableDiffusionAPIKey() => stableDiffusionAPIKey;
    public string GetChatGPTAPIKey() => chatGPTAPIKey;
    public string GetChatGPTAPIUrl() => chatGPTAPIUrl;
}

/// <summary>
/// 游戏数据类
/// </summary>
[Serializable]
public class GameData
{
    public int gold = 1000; // 初始金币
    public Dictionary<string, int> materials = new Dictionary<string, int>(); // 材料字典
    public List<BuildingStyle> unlockedStyles = new List<BuildingStyle>(); // 已解锁的民居风格
    public List<string> completedTasks = new List<string>(); // 已完成的任务ID
    public List<string> unlockedAchievements = new List<string>(); // 已解锁的成就ID
    public float currentSatisfaction = 50f; // 当前游客满意度
    public BuildingStyle currentBuildingStyle = BuildingStyle.Jiangnan; // 当前选择的民居风格
    public int totalVisitors = 0; // 总接待游客数

    // 序列化辅助
    public List<string> materialKeys = new List<string>();
    public List<int> materialValues = new List<int>();

    public void SerializeMaterials()
    {
        materialKeys.Clear();
        materialValues.Clear();
        foreach (var kvp in materials)
        {
            materialKeys.Add(kvp.Key);
            materialValues.Add(kvp.Value);
        }
    }

    public void DeserializeMaterials()
    {
        materials.Clear();
        for (int i = 0; i < materialKeys.Count && i < materialValues.Count; i++)
        {
            materials[materialKeys[i]] = materialValues[i];
        }
    }
}

/// <summary>
/// 民居风格枚举
/// </summary>
public enum BuildingStyle
{
    Jiangnan,      // 江南水乡
    HakkaTulou,    // 福建客家土楼
    Siheyuan,      // 北方四合院
    Diaojiaolou,   // 云南吊脚楼
    MongolianYurt, // 蒙古族蒙古包
    HainanBoatHouse // 海南船型屋
}

