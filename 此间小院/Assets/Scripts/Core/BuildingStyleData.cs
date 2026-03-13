using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 民居风格数据配置
/// </summary>
[CreateAssetMenu(fileName = "BuildingStyleData", menuName = "Game/BuildingStyleData")]
public class BuildingStyleData : ScriptableObject
{
    [Header("基本信息")]
    public BuildingStyle style;
    public string styleName;
    public string description;
    public Sprite previewImage;

    [Header("建造特色")]
    public List<string> buildingFeatures = new List<string>();
    public List<string> aiGenerationKeywords = new List<string>(); // AI生成关键词

    [Header("民宿经营亮点")]
    public string managementHighlight;
    public List<VisitorType> exclusiveVisitors = new List<VisitorType>(); // 专属游客类型

    [Header("核心民俗任务")]
    public List<FolkTaskData> folkTasks = new List<FolkTaskData>();

    [Header("所需材料")]
    public List<MaterialRequirement> requiredMaterials = new List<MaterialRequirement>();

    [Header("解锁条件")]
    public int unlockCost = 5000; // 解锁所需金币
    public List<string> prerequisiteTasks = new List<string>(); // 前置任务
}

/// <summary>
/// 游客类型
/// </summary>
public enum VisitorType
{
    LiteraryTourist,      // 文艺游客
    PhotographyEnthusiast, // 摄影爱好者
    FolkResearcher,       // 民俗研究游客
    FamilyTourist,        // 家庭游客
    IntangibleHeritageLover, // 非遗爱好者
    ElderlyTourist,       // 老年游客
    Backpacker,           // 背包客
    EthnicCultureLover,    // 民族文化爱好者
    OutdoorTourist,        // 户外游客
    ParentChildTourist,    // 亲子游客
    IslandTourist,         // 海岛游客
    CulturalCreativeLover // 文创爱好者
}

/// <summary>
/// 民俗任务数据
/// </summary>
[Serializable]
public class FolkTaskData
{
    public string taskId;
    public string taskName;
    public string description;
    public int goldReward;
    public Dictionary<string, int> materialReward = new Dictionary<string, int>();
    public int satisfactionBonus; // 满意度加成
}

/// <summary>
/// 材料需求
/// </summary>
[Serializable]
public class MaterialRequirement
{
    public string materialType;
    public int amount;
}

