using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 任务管理器，负责任务进度跟踪、成就解锁
/// </summary>
public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    [Header("任务配置")]
    public List<TaskData> allTasks = new List<TaskData>();
    public List<AchievementData> allAchievements = new List<AchievementData>();

    // 事件
    public event Action<TaskData> OnTaskCompleted;
    public event Action<AchievementData> OnAchievementUnlocked;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeTasks();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeTasks()
    {
        // 初始化新手任务
        CreateNewbieTasks();
        // 初始化进阶任务
        CreateAdvancedTasks();
        // 初始化挑战任务
        CreateChallengeTasks();
    }

    /// <summary>
    /// 检查任务完成
    /// </summary>
    public void CheckTaskCompletion(string taskId)
    {
        TaskData task = allTasks.Find(t => t.taskId == taskId);
        if (task != null && !task.isCompleted)
        {
            task.isCompleted = true;
            OnTaskCompleted?.Invoke(task);

            // 发放奖励
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddGold(task.goldReward);
                foreach (var material in task.materialReward)
                {
                    GameManager.Instance.AddMaterial(material.Key, material.Value);
                }
                GameManager.Instance.gameData.completedTasks.Add(taskId);
            }

            // 检查是否解锁新民居
            CheckStyleUnlock(task);
        }
    }

    /// <summary>
    /// 检查成就解锁
    /// </summary>
    public void CheckAchievements()
    {
        foreach (var achievement in allAchievements)
        {
            if (!achievement.isUnlocked && CheckAchievementCondition(achievement))
            {
                achievement.isUnlocked = true;
                OnAchievementUnlocked?.Invoke(achievement);

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.gameData.unlockedAchievements.Add(achievement.achievementId);
                    GameManager.Instance.AddGold(achievement.goldReward);
                }
            }
        }
    }

    /// <summary>
    /// 检查成就条件
    /// </summary>
    private bool CheckAchievementCondition(AchievementData achievement)
    {
        switch (achievement.achievementType)
        {
            case AchievementType.Building:
                return CheckBuildingAchievement(achievement);
            case AchievementType.Management:
                return CheckManagementAchievement(achievement);
            case AchievementType.Culture:
                return CheckCultureAchievement(achievement);
            default:
                return false;
        }
    }

    private bool CheckBuildingAchievement(AchievementData achievement)
    {
        if (GameManager.Instance == null) return false;

        switch (achievement.achievementId)
        {
            case "unlock_all_styles":
                return GameManager.Instance.gameData.unlockedStyles.Count >= 6;
            case "ai_generate_10":
                // TODO: 跟踪AI生成次数
                return false;
            case "build_complete_yurt":
                return CheckCompleteBuilding(BuildingStyle.MongolianYurt);
            case "build_complete_boat_house":
                return CheckCompleteBuilding(BuildingStyle.HainanBoatHouse);
            default:
                return false;
        }
    }

    private bool CheckManagementAchievement(AchievementData achievement)
    {
        if (GameManager.Instance == null) return false;

        switch (achievement.achievementId)
        {
            case "receive_all_visitors":
                // TODO: 跟踪接待的游客类型
                return false;
            case "satisfaction_10_times":
                // TODO: 跟踪满意度≥80的次数
                return false;
            case "complete_10_folk_tasks":
                return GameManager.Instance.gameData.completedTasks.Count >= 10;
            default:
                return false;
        }
    }

    private bool CheckCultureAchievement(AchievementData achievement)
    {
        if (GameManager.Instance == null) return false;

        switch (achievement.achievementId)
        {
            case "unlock_all_culture":
                // TODO: 检查解锁的文化知识数量
                return false;
            case "complete_5_ethnic_tasks":
                return GameManager.Instance.gameData.completedTasks.Count >= 5;
            default:
                return false;
        }
    }

    private bool CheckCompleteBuilding(BuildingStyle style)
    {
        if (BuildingManager.Instance == null) return false;
        return BuildingManager.Instance.currentStyle == style && 
               BuildingManager.Instance.placedComponents.Count >= 5;
    }

    /// <summary>
    /// 检查风格解锁
    /// </summary>
    private void CheckStyleUnlock(TaskData task)
    {
        if (task.unlocksStyle != BuildingStyle.Jiangnan)
        {
            GameManager.Instance?.UnlockBuildingStyle(task.unlocksStyle);
        }
    }

    // 创建任务数据
    private void CreateNewbieTasks()
    {
        TaskData task1 = new TaskData
        {
            taskId = "newbie_build_jiangnan",
            taskName = "建造江南水乡基础民宿",
            description = "使用基础构件搭建一间江南水乡风格的民宿",
            taskType = TaskType.Newbie,
            goldReward = 500,
            materialReward = new Dictionary<string, int> { { "木材", 10 } },
            unlocksStyle = BuildingStyle.Jiangnan
        };
        allTasks.Add(task1);

        TaskData task2 = new TaskData
        {
            taskId = "newbie_receive_visitor",
            taskName = "首次接待游客",
            description = "接待第一位游客，体验经营流程",
            taskType = TaskType.Newbie,
            goldReward = 300,
            materialReward = new Dictionary<string, int>()
        };
        allTasks.Add(task2);
    }

    private void CreateAdvancedTasks()
    {
        // 解锁蒙古包
        TaskData task1 = new TaskData
        {
            taskId = "advanced_unlock_yurt",
            taskName = "解锁蒙古包",
            description = "完成3个江南水乡民俗任务，解锁蒙古包风格",
            taskType = TaskType.Advanced,
            goldReward = 1000,
            materialReward = new Dictionary<string, int> { { "毡布", 5 } },
            unlocksStyle = BuildingStyle.MongolianYurt,
            prerequisiteTaskCount = 3
        };
        allTasks.Add(task1);

        // 解锁船型屋
        TaskData task2 = new TaskData
        {
            taskId = "advanced_unlock_boat_house",
            taskName = "解锁海南船型屋",
            description = "完成3个蒙古包民俗任务，解锁船型屋风格",
            taskType = TaskType.Advanced,
            goldReward = 1000,
            materialReward = new Dictionary<string, int> { { "竹木", 5 } },
            unlocksStyle = BuildingStyle.HainanBoatHouse,
            prerequisiteTaskCount = 3
        };
        allTasks.Add(task2);
    }

    private void CreateChallengeTasks()
    {
        TaskData task1 = new TaskData
        {
            taskId = "challenge_build_yurt",
            taskName = "草原搭建完整蒙古包",
            description = "在草原场景搭建完整的蒙古包民宿，包含所有核心构件",
            taskType = TaskType.Challenge,
            goldReward = 2000,
            materialReward = new Dictionary<string, int> { { "毡布", 10 }, { "木材", 20 } }
        };
        allTasks.Add(task1);

        TaskData task2 = new TaskData
        {
            taskId = "challenge_complete_5_folk",
            taskName = "完成5个地域民俗任务",
            description = "在不同地域完成5个民俗任务",
            taskType = TaskType.Challenge,
            goldReward = 1500,
            materialReward = new Dictionary<string, int>()
        };
        allTasks.Add(task2);
    }
}

/// <summary>
/// 任务数据
/// </summary>
[Serializable]
public class TaskData
{
    public string taskId;
    public string taskName;
    public string description;
    public TaskType taskType;
    public int goldReward;
    public Dictionary<string, int> materialReward = new Dictionary<string, int>();
    public BuildingStyle unlocksStyle = BuildingStyle.Jiangnan;
    public int prerequisiteTaskCount = 0;
    public bool isCompleted = false;

    // 序列化辅助
    public List<string> materialKeys = new List<string>();
    public List<int> materialValues = new List<int>();

    public void SerializeMaterials()
    {
        materialKeys.Clear();
        materialValues.Clear();
        foreach (var kvp in materialReward)
        {
            materialKeys.Add(kvp.Key);
            materialValues.Add(kvp.Value);
        }
    }
}

/// <summary>
/// 任务类型
/// </summary>
public enum TaskType
{
    Newbie,    // 新手任务
    Advanced,  // 进阶任务
    Challenge  // 挑战任务
}

/// <summary>
/// 成就数据
/// </summary>
[Serializable]
public class AchievementData
{
    public string achievementId;
    public string achievementName;
    public string description;
    public AchievementType achievementType;
    public int goldReward;
    public string culturalSlogan; // 文化标语
    public bool isUnlocked = false;
}

/// <summary>
/// 成就类型
/// </summary>
public enum AchievementType
{
    Building,   // 建造成就
    Management, // 经营成就
    Culture     // 文化成就
}

