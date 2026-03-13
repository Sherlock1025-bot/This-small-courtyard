using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏数据序列化辅助类，解决Dictionary序列化问题
/// </summary>
public static class GameDataSerializer
{
    /// <summary>
    /// 序列化GameData
    /// </summary>
    public static string Serialize(GameData data)
    {
        // 序列化材料字典
        data.SerializeMaterials();
        
        // 序列化枚举列表为字符串列表
        SerializableGameData serializable = new SerializableGameData
        {
            gold = data.gold,
            materialKeys = data.materialKeys,
            materialValues = data.materialValues,
            unlockedStyleNames = new List<string>(),
            completedTasks = data.completedTasks,
            unlockedAchievements = data.unlockedAchievements,
            currentSatisfaction = data.currentSatisfaction,
            currentBuildingStyleName = data.currentBuildingStyle.ToString(),
            totalVisitors = data.totalVisitors
        };

        foreach (var style in data.unlockedStyles)
        {
            serializable.unlockedStyleNames.Add(style.ToString());
        }

        return JsonUtility.ToJson(serializable);
    }

    /// <summary>
    /// 反序列化GameData
    /// </summary>
    public static GameData Deserialize(string json)
    {
        SerializableGameData serializable = JsonUtility.FromJson<SerializableGameData>(json);
        GameData data = new GameData
        {
            gold = serializable.gold,
            materialKeys = serializable.materialKeys,
            materialValues = serializable.materialValues,
            unlockedStyles = new List<BuildingStyle>(),
            completedTasks = serializable.completedTasks,
            unlockedAchievements = serializable.unlockedAchievements,
            currentSatisfaction = serializable.currentSatisfaction,
            totalVisitors = serializable.totalVisitors
        };

        // 反序列化材料字典
        data.DeserializeMaterials();

        // 反序列化风格列表
        foreach (var styleName in serializable.unlockedStyleNames)
        {
            if (Enum.TryParse<BuildingStyle>(styleName, out BuildingStyle style))
            {
                data.unlockedStyles.Add(style);
            }
        }

        // 反序列化当前风格
        if (Enum.TryParse<BuildingStyle>(serializable.currentBuildingStyleName, out BuildingStyle currentStyle))
        {
            data.currentBuildingStyle = currentStyle;
        }

        return data;
    }
}

/// <summary>
/// 可序列化的游戏数据
/// </summary>
[Serializable]
public class SerializableGameData
{
    public int gold;
    public List<string> materialKeys;
    public List<int> materialValues;
    public List<string> unlockedStyleNames;
    public List<string> completedTasks;
    public List<string> unlockedAchievements;
    public float currentSatisfaction;
    public string currentBuildingStyleName;
    public int totalVisitors;
}

