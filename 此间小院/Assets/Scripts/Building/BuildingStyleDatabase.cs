using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 民居风格数据库，管理所有民居风格配置
/// </summary>
public class BuildingStyleDatabase : MonoBehaviour
{
    public static BuildingStyleDatabase Instance { get; private set; }

    [Header("民居风格数据")]
    public List<BuildingStyleData> styleDataList = new List<BuildingStyleData>();

    private Dictionary<BuildingStyle, BuildingStyleData> styleDict = new Dictionary<BuildingStyle, BuildingStyleData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDatabase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeDatabase()
    {
        foreach (var styleData in styleDataList)
        {
            if (styleData != null)
            {
                styleDict[styleData.style] = styleData;
            }
        }
    }

    /// <summary>
    /// 获取风格数据
    /// </summary>
    public BuildingStyleData GetStyleData(BuildingStyle style)
    {
        return styleDict.ContainsKey(style) ? styleDict[style] : null;
    }

    /// <summary>
    /// 获取所有已解锁的风格
    /// </summary>
    public List<BuildingStyleData> GetUnlockedStyles()
    {
        List<BuildingStyleData> unlocked = new List<BuildingStyleData>();
        if (GameManager.Instance != null)
        {
            foreach (var style in GameManager.Instance.gameData.unlockedStyles)
            {
                if (styleDict.ContainsKey(style))
                {
                    unlocked.Add(styleDict[style]);
                }
            }
        }
        return unlocked;
    }
}

