using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 经营管理器，负责游客接待、满意度计算、资源获取
/// </summary>
public class ManagementManager : MonoBehaviour
{
    public static ManagementManager Instance { get; private set; }

    [Header("经营配置")]
    [SerializeField] private int baseGoldPerVisitor = 50;
    [SerializeField] private float satisfactionDecayRate = 1f; // 满意度衰减率

    [Header("当前经营状态")]
    public List<Visitor> currentVisitors = new List<Visitor>();
    public float currentSatisfaction = 50f;

    // 事件
    public event Action<Visitor> OnVisitorArrived;
    public event Action<Visitor> OnVisitorLeft;
    public event Action<float> OnSatisfactionChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            currentSatisfaction = GameManager.Instance.gameData.currentSatisfaction;
        }
    }

    private void Update()
    {
        // 满意度自然衰减
        if (currentSatisfaction > 0)
        {
            currentSatisfaction -= satisfactionDecayRate * Time.deltaTime;
            currentSatisfaction = Mathf.Max(0, currentSatisfaction);
            OnSatisfactionChanged?.Invoke(currentSatisfaction);
        }
    }

    /// <summary>
    /// 接待游客
    /// </summary>
    public void ReceiveVisitor(VisitorType visitorType)
    {
        BuildingStyle currentStyle = BuildingStyle.Jiangnan;
        if (GameManager.Instance != null)
        {
            currentStyle = GameManager.Instance.gameData.currentBuildingStyle;
        }

        Visitor visitor = new Visitor
        {
            visitorId = System.Guid.NewGuid().ToString(),
            visitorType = visitorType,
            arrivalTime = Time.time,
            satisfaction = currentSatisfaction,
            requiredStyle = currentStyle
        };

        currentVisitors.Add(visitor);
        OnVisitorArrived?.Invoke(visitor);

        // 计算奖励
        CalculateVisitorReward(visitor);
    }

    /// <summary>
    /// AI匹配游客
    /// </summary>
    public void MatchVisitorWithAI()
    {
        BuildingStyle currentStyle = BuildingStyle.Jiangnan;
        if (GameManager.Instance != null)
        {
            currentStyle = GameManager.Instance.gameData.currentBuildingStyle;
        }

        // 使用AI推荐合适的游客类型
        AIManager.Instance?.RecommendVisitor(currentStyle, (visitorType) =>
        {
            ReceiveVisitor(visitorType);
        });
    }

    /// <summary>
    /// 计算游客奖励
    /// </summary>
    private void CalculateVisitorReward(Visitor visitor)
    {
        float satisfaction = CalculateSatisfaction();
        int goldReward = Mathf.RoundToInt(baseGoldPerVisitor * (satisfaction / 100f));

        // 满意度≥80分双倍奖励
        if (satisfaction >= 80f)
        {
            goldReward *= 2;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(goldReward);
            GameManager.Instance.gameData.totalVisitors++;
        }

        // 游客离开
        StartCoroutine(VisitorLeaveCoroutine(visitor, 3f));
    }

    /// <summary>
    /// 计算满意度
    /// </summary>
    public float CalculateSatisfaction()
    {
        float satisfaction = 50f; // 基础满意度

        // 建造完整性加成
        if (BuildingManager.Instance != null)
        {
            int componentCount = BuildingManager.Instance.placedComponents.Count;
            satisfaction += componentCount * 5f; // 每个构件+5分
        }

        // 设施配套度加成
        // TODO: 根据已解锁的体验项目计算

        // 文化体验丰富度加成
        // TODO: 根据完成的民俗任务计算

        satisfaction = Mathf.Clamp(satisfaction, 0f, 100f);
        currentSatisfaction = satisfaction;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.gameData.currentSatisfaction = satisfaction;
        }

        OnSatisfactionChanged?.Invoke(satisfaction);
        return satisfaction;
    }

    /// <summary>
    /// 完成民俗任务
    /// </summary>
    public void CompleteFolkTask(string taskId)
    {
        BuildingStyle currentStyle = BuildingStyle.Jiangnan;
        if (GameManager.Instance != null)
        {
            currentStyle = GameManager.Instance.gameData.currentBuildingStyle;
        }

        BuildingStyleData styleData = BuildingStyleDatabase.Instance?.GetStyleData(currentStyle);
        if (styleData != null)
        {
            FolkTaskData task = styleData.folkTasks.Find(t => t.taskId == taskId);
            if (task != null)
            {
                // 发放奖励
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddGold(task.goldReward);
                    foreach (var material in task.materialReward)
                    {
                        GameManager.Instance.AddMaterial(material.Key, material.Value);
                    }
                    GameManager.Instance.gameData.completedTasks.Add(taskId);

                    // 满意度加成
                    currentSatisfaction += task.satisfactionBonus;
                    currentSatisfaction = Mathf.Clamp(currentSatisfaction, 0f, 100f);
                    OnSatisfactionChanged?.Invoke(currentSatisfaction);
                }

                // 检查任务成就
                TaskManager.Instance?.CheckTaskCompletion(taskId);
            }
        }
    }

    /// <summary>
    /// 游客离开协程
    /// </summary>
    private System.Collections.IEnumerator VisitorLeaveCoroutine(Visitor visitor, float delay)
    {
        yield return new WaitForSeconds(delay);
        currentVisitors.Remove(visitor);
        OnVisitorLeft?.Invoke(visitor);
    }

    /// <summary>
    /// 获取AI经营建议
    /// </summary>
    public void GetManagementAdvice(System.Action<string> onAdviceReceived)
    {
        BuildingStyle currentStyle = BuildingStyle.Jiangnan;
        if (GameManager.Instance != null)
        {
            currentStyle = GameManager.Instance.gameData.currentBuildingStyle;
        }

        AIManager.Instance?.GetManagementAdvice(currentStyle, currentSatisfaction, currentVisitors.Count, (advice) =>
        {
            onAdviceReceived?.Invoke(advice);
        });
    }
}

/// <summary>
/// 游客数据
/// </summary>
[Serializable]
public class Visitor
{
    public string visitorId;
    public VisitorType visitorType;
    public float arrivalTime;
    public float satisfaction;
    public BuildingStyle requiredStyle;
}

