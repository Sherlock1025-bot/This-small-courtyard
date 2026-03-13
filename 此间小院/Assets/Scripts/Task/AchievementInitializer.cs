using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 成就初始化器，创建所有成就数据
/// </summary>
public class AchievementInitializer : MonoBehaviour
{
    [ContextMenu("初始化所有成就")]
    public void InitializeAllAchievements()
    {
        if (TaskManager.Instance == null)
        {
            Debug.LogError("TaskManager未找到！");
            return;
        }

        TaskManager.Instance.allAchievements.Clear();

        // 建造成就
        CreateBuildingAchievements();
        
        // 经营成就
        CreateManagementAchievements();
        
        // 文化成就
        CreateCultureAchievements();

        Debug.Log($"已初始化 {TaskManager.Instance.allAchievements.Count} 个成就");
    }

    private void CreateBuildingAchievements()
    {
        AchievementData achievement1 = new AchievementData
        {
            achievementId = "unlock_all_styles",
            achievementName = "民居收藏家",
            description = "解锁全部6种传统民居风格",
            achievementType = AchievementType.Building,
            goldReward = 5000,
            culturalSlogan = "传承千年建筑智慧，守护民族文化遗产"
        };
        TaskManager.Instance.allAchievements.Add(achievement1);

        AchievementData achievement2 = new AchievementData
        {
            achievementId = "ai_generate_10",
            achievementName = "AI建造师",
            description = "使用AI生成10个建筑构件",
            achievementType = AchievementType.Building,
            goldReward = 3000,
            culturalSlogan = "科技赋能传统，创新传承文化"
        };
        TaskManager.Instance.allAchievements.Add(achievement2);

        AchievementData achievement3 = new AchievementData
        {
            achievementId = "build_complete_yurt",
            achievementName = "草原风情",
            description = "搭建完整的蒙古包民宿",
            achievementType = AchievementType.Building,
            goldReward = 2000,
            culturalSlogan = "天苍苍，野茫茫，风吹草低见牛羊"
        };
        TaskManager.Instance.allAchievements.Add(achievement3);

        AchievementData achievement4 = new AchievementData
        {
            achievementId = "build_complete_boat_house",
            achievementName = "海岛风情",
            description = "搭建完整的海南船型屋民宿",
            achievementType = AchievementType.Building,
            goldReward = 2000,
            culturalSlogan = "椰风海韵，黎族智慧，船型屋承载千年记忆"
        };
        TaskManager.Instance.allAchievements.Add(achievement4);
    }

    private void CreateManagementAchievements()
    {
        AchievementData achievement1 = new AchievementData
        {
            achievementId = "receive_all_visitors",
            achievementName = "宾至如归",
            description = "接待所有类型的游客",
            achievementType = AchievementType.Management,
            goldReward = 4000,
            culturalSlogan = "有朋自远方来，不亦乐乎"
        };
        TaskManager.Instance.allAchievements.Add(achievement1);

        AchievementData achievement2 = new AchievementData
        {
            achievementId = "satisfaction_10_times",
            achievementName = "优质服务",
            description = "连续10次游客满意度≥80分",
            achievementType = AchievementType.Management,
            goldReward = 3000,
            culturalSlogan = "用心服务，传承文化，让每一位游客满意而归"
        };
        TaskManager.Instance.allAchievements.Add(achievement2);

        AchievementData achievement3 = new AchievementData
        {
            achievementId = "complete_10_folk_tasks",
            achievementName = "民俗达人",
            description = "完成10个民俗任务",
            achievementType = AchievementType.Management,
            goldReward = 2500,
            culturalSlogan = "体验传统民俗，感受文化魅力"
        };
        TaskManager.Instance.allAchievements.Add(achievement3);
    }

    private void CreateCultureAchievements()
    {
        AchievementData achievement1 = new AchievementData
        {
            achievementId = "unlock_all_culture",
            achievementName = "文化传承者",
            description = "解锁全部民居文化知识",
            achievementType = AchievementType.Culture,
            goldReward = 5000,
            culturalSlogan = "传承文化，守护传统，让历史照亮未来"
        };
        TaskManager.Instance.allAchievements.Add(achievement1);

        AchievementData achievement2 = new AchievementData
        {
            achievementId = "complete_5_ethnic_tasks",
            achievementName = "民族文化交流",
            description = "完成5个不同民族的民俗任务",
            achievementType = AchievementType.Culture,
            goldReward = 3000,
            culturalSlogan = "五十六个民族，五十六朵花，共同传承中华文化"
        };
        TaskManager.Instance.allAchievements.Add(achievement2);
    }
}

