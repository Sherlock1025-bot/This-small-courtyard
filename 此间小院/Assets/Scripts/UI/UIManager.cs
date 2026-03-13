using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// UI管理器，负责所有UI界面管理
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("主界面")]
    public GameObject mainPanel;
    public GameObject buildingPanel;
    public GameObject managementPanel;
    public GameObject culturePanel;
    public GameObject styleSwitchPanel;

    [Header("资源显示")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI materialsText;
    public TextMeshProUGUI satisfactionText;

    [Header("建造界面")]
    public Transform componentListParent;
    public GameObject componentButtonPrefab;
    public InputField aiKeywordInput;
    public Button aiGenerateButton;
    public Button aiGenerateWholeButton;

    // 如果没有预制体，运行时创建
    private bool uiInitialized = false;

    [Header("经营界面")]
    public Button receiveVisitorButton;
    public Button aiMatchVisitorButton;
    public Button getAdviceButton;
    public Transform visitorListParent;
    public GameObject visitorInfoPrefab;
    public TextMeshProUGUI adviceText;

    [Header("任务界面")]
    public Transform taskListParent;
    public GameObject taskItemPrefab;
    public Transform achievementListParent;
    public GameObject achievementItemPrefab;

    [Header("文化解锁界面")]
    public Transform cultureListParent;
    public GameObject cultureItemPrefab;
    public TextMeshProUGUI cultureDescriptionText;
    public Button playAudioButton;

    [Header("消息提示")]
    public GameObject messagePanel;
    public TextMeshProUGUI messageText;

    [Header("风格切换")]
    public Transform styleListParent;
    public GameObject styleButtonPrefab;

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
        InitializeUI();
        RegisterEvents();
    }

    private void InitializeUI()
    {
        if (uiInitialized) return;

        // 如果没有预制体，创建基础UI
        if (componentButtonPrefab == null)
        {
            CreateBasicUI();
        }

        // 初始化资源显示
        UpdateResourceDisplay();
        
        // 初始化建造界面
        InitializeBuildingUI();
        
        // 初始化经营界面
        InitializeManagementUI();
        
        // 初始化任务界面
        InitializeTaskUI();
        
        // 初始化文化界面
        InitializeCultureUI();
        
        // 初始化风格切换
        InitializeStyleSwitchUI();

        uiInitialized = true;
    }

    private void CreateBasicUI()
    {
        // 创建基础UI元素（如果预制体不存在）
        if (componentListParent == null)
        {
            GameObject parent = new GameObject("ComponentList");
            parent.transform.SetParent(mainPanel?.transform ?? transform, false);
            componentListParent = parent.transform;
        }

        if (componentButtonPrefab == null)
        {
            componentButtonPrefab = SimpleUIHelper.CreateButton("ComponentButton", "构件", null);
        }
    }

    private void RegisterEvents()
    {
        // 注册游戏事件
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGoldChanged += UpdateGoldDisplay;
            GameManager.Instance.OnMaterialsChanged += UpdateMaterialsDisplay;
            GameManager.Instance.OnBuildingStyleUnlocked += OnStyleUnlocked;
        }

        if (ManagementManager.Instance != null)
        {
            ManagementManager.Instance.OnSatisfactionChanged += UpdateSatisfactionDisplay;
            ManagementManager.Instance.OnVisitorArrived += OnVisitorArrived;
            ManagementManager.Instance.OnVisitorLeft += OnVisitorLeft;
        }

        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.OnTaskCompleted += OnTaskCompleted;
            TaskManager.Instance.OnAchievementUnlocked += OnAchievementUnlocked;
        }

        // 按钮事件
        if (receiveVisitorButton != null)
            receiveVisitorButton.onClick.AddListener(() => ManagementManager.Instance?.MatchVisitorWithAI());
        
        if (aiMatchVisitorButton != null)
            aiMatchVisitorButton.onClick.AddListener(() => ManagementManager.Instance?.MatchVisitorWithAI());
        
        if (getAdviceButton != null)
            getAdviceButton.onClick.AddListener(() => 
            {
                ManagementManager.Instance?.GetManagementAdvice((advice) =>
                {
                    if (adviceText != null)
                        adviceText.text = advice;
                });
            });

        if (aiGenerateButton != null)
            aiGenerateButton.onClick.AddListener(OnAIGenerateComponent);
        
        if (aiGenerateWholeButton != null)
            aiGenerateWholeButton.onClick.AddListener(OnAIGenerateWhole);
    }

    private void InitializeBuildingUI()
    {
        // 加载构件列表
        if (BuildingManager.Instance != null && componentListParent != null)
        {
            foreach (var prefab in BuildingManager.Instance.componentPrefabs)
            {
                BuildingComponent comp = prefab.GetComponent<BuildingComponent>();
                if (comp != null)
                {
                    GameObject button = Instantiate(componentButtonPrefab, componentListParent);
                    Button btn = button.GetComponent<Button>();
                    TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>();
                    if (text != null)
                        text.text = comp.componentName;
                    
                    if (btn != null)
                        btn.onClick.AddListener(() => BuildingManager.Instance?.SelectComponent(comp.componentId));
                }
            }
        }
    }

    private void InitializeManagementUI()
    {
        // 初始化游客列表
        UpdateVisitorList();
    }

    private void InitializeTaskUI()
    {
        if (TaskManager.Instance != null)
        {
            // 加载任务列表
            if (taskListParent != null)
            {
                foreach (var task in TaskManager.Instance.allTasks)
                {
                    GameObject item = Instantiate(taskItemPrefab, taskListParent);
                    TextMeshProUGUI nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
                    TextMeshProUGUI descText = item.transform.Find("Description")?.GetComponent<TextMeshProUGUI>();
                    Image statusImage = item.transform.Find("Status")?.GetComponent<Image>();

                    if (nameText != null) nameText.text = task.taskName;
                    if (descText != null) descText.text = task.description;
                    if (statusImage != null) statusImage.color = task.isCompleted ? Color.green : Color.gray;
                }
            }

            // 加载成就列表
            if (achievementListParent != null)
            {
                foreach (var achievement in TaskManager.Instance.allAchievements)
                {
                    GameObject item = Instantiate(achievementItemPrefab, achievementListParent);
                    TextMeshProUGUI nameText = item.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
                    TextMeshProUGUI descText = item.transform.Find("Description")?.GetComponent<TextMeshProUGUI>();
                    Image statusImage = item.transform.Find("Status")?.GetComponent<Image>();

                    if (nameText != null) nameText.text = achievement.achievementName;
                    if (descText != null) descText.text = achievement.description;
                    if (statusImage != null) statusImage.color = achievement.isUnlocked ? Color.yellow : Color.gray;
                }
            }
        }
    }

    private void InitializeCultureUI()
    {
        // TODO: 加载文化知识列表
    }

    private void InitializeStyleSwitchUI()
    {
        if (BuildingStyleDatabase.Instance != null && styleListParent != null)
        {
            var unlockedStyles = BuildingStyleDatabase.Instance.GetUnlockedStyles();
            foreach (var styleData in unlockedStyles)
            {
                GameObject button = Instantiate(styleButtonPrefab, styleListParent);
                Button btn = button.GetComponent<Button>();
                TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>();
                Image image = button.GetComponent<Image>();

                if (text != null) text.text = styleData.styleName;
                if (image != null && styleData.previewImage != null)
                    image.sprite = styleData.previewImage;

                if (btn != null)
                {
                    BuildingStyle style = styleData.style;
                    btn.onClick.AddListener(() => BuildingManager.Instance?.SwitchBuildingStyle(style));
                }
            }
        }
    }

    // UI更新方法
    public void UpdateResourceDisplay()
    {
        UpdateGoldDisplay(GameManager.Instance?.gameData.gold ?? 0);
        UpdateMaterialsDisplay(GameManager.Instance?.gameData.materials ?? new System.Collections.Generic.Dictionary<string, int>());
        UpdateSatisfactionDisplay(ManagementManager.Instance?.currentSatisfaction ?? 50f);
    }

    private void UpdateGoldDisplay(int gold)
    {
        if (goldText != null)
            goldText.text = $"金币: {gold}";
    }

    private void UpdateMaterialsDisplay(System.Collections.Generic.Dictionary<string, int> materials)
    {
        if (materialsText != null)
        {
            string text = "材料: ";
            foreach (var mat in materials)
            {
                text += $"{mat.Key}:{mat.Value} ";
            }
            materialsText.text = text;
        }
    }

    private void UpdateSatisfactionDisplay(float satisfaction)
    {
        if (satisfactionText != null)
            satisfactionText.text = $"满意度: {satisfaction:F1}/100";
    }

    private void UpdateVisitorList()
    {
        if (visitorListParent == null || ManagementManager.Instance == null) return;

        // 清除旧列表
        foreach (Transform child in visitorListParent)
        {
            Destroy(child.gameObject);
        }

        // 添加当前游客
        foreach (var visitor in ManagementManager.Instance.currentVisitors)
        {
            GameObject item = Instantiate(visitorInfoPrefab, visitorListParent);
            TextMeshProUGUI text = item.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
                text.text = GetVisitorTypeName(visitor.visitorType);
        }
    }

    private string GetVisitorTypeName(VisitorType type)
    {
        switch (type)
        {
            case VisitorType.LiteraryTourist: return "文艺游客";
            case VisitorType.PhotographyEnthusiast: return "摄影爱好者";
            case VisitorType.FamilyTourist: return "家庭游客";
            case VisitorType.FolkResearcher: return "民俗研究游客";
            case VisitorType.IntangibleHeritageLover: return "非遗爱好者";
            case VisitorType.ElderlyTourist: return "老年游客";
            case VisitorType.Backpacker: return "背包客";
            case VisitorType.EthnicCultureLover: return "民族文化爱好者";
            case VisitorType.OutdoorTourist: return "户外游客";
            case VisitorType.ParentChildTourist: return "亲子游客";
            case VisitorType.IslandTourist: return "海岛游客";
            case VisitorType.CulturalCreativeLover: return "文创爱好者";
            default: return "游客";
        }
    }

    // AI生成
    private void OnAIGenerateComponent()
    {
        if (aiKeywordInput == null || BuildingManager.Instance == null) return;

        string keyword = aiKeywordInput.text;
        if (string.IsNullOrEmpty(keyword))
        {
            ShowMessage("请输入关键词！");
            return;
        }

        BuildingStyle currentStyle = GameManager.Instance?.gameData.currentBuildingStyle ?? BuildingStyle.Jiangnan;
        BuildingManager.Instance.GenerateComponentWithAI(keyword, currentStyle, (component) =>
        {
            if (component != null)
            {
                ShowMessage("AI生成成功！");
            }
            else
            {
                ShowMessage("AI生成失败，请检查API配置");
            }
        });
    }

    private void OnAIGenerateWhole()
    {
        if (aiKeywordInput == null || BuildingManager.Instance == null) return;

        string keyword = aiKeywordInput.text;
        BuildingStyle currentStyle = GameManager.Instance?.gameData.currentBuildingStyle ?? BuildingStyle.Jiangnan;
        BuildingManager.Instance.GenerateWholeBuildingWithAI(keyword, currentStyle, (components) =>
        {
            if (components != null && components.Count > 0)
            {
                ShowMessage($"AI生成整院成功！共{components.Count}个构件");
            }
            else
            {
                ShowMessage("AI生成失败，请检查API配置");
            }
        });
    }

    // 事件回调
    private void OnVisitorArrived(Visitor visitor)
    {
        UpdateVisitorList();
        ShowMessage($"{GetVisitorTypeName(visitor.visitorType)}已到达！");
    }

    private void OnVisitorLeft(Visitor visitor)
    {
        UpdateVisitorList();
    }

    private void OnTaskCompleted(TaskData task)
    {
        ShowMessage($"任务完成：{task.taskName}！获得{task.goldReward}金币");
        InitializeTaskUI(); // 刷新任务列表
    }

    private void OnAchievementUnlocked(AchievementData achievement)
    {
        ShowMessage($"成就解锁：{achievement.achievementName}！{achievement.culturalSlogan}");
        InitializeTaskUI(); // 刷新成就列表
    }

    private void OnStyleUnlocked(BuildingStyle style)
    {
        ShowMessage($"新民居风格已解锁！");
        InitializeStyleSwitchUI(); // 刷新风格列表
    }

    // 公共方法
    public void ShowMessage(string message)
    {
        if (messagePanel != null && messageText != null)
        {
            messageText.text = message;
            messagePanel.SetActive(true);
            Invoke(nameof(HideMessage), 3f);
        }
    }

    private void HideMessage()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    public void ShowCulturalInfo(string componentName, string description)
    {
        if (cultureDescriptionText != null)
        {
            cultureDescriptionText.text = $"{componentName}\n\n{description}";
        }
    }

    // 界面切换
    public void ShowBuildingPanel()
    {
        if (buildingPanel != null) buildingPanel.SetActive(true);
        if (managementPanel != null) managementPanel.SetActive(false);
    }

    public void ShowManagementPanel()
    {
        if (buildingPanel != null) buildingPanel.SetActive(false);
        if (managementPanel != null) managementPanel.SetActive(true);
    }

    public void ShowCulturePanel()
    {
        if (culturePanel != null) culturePanel.SetActive(!culturePanel.activeSelf);
    }

    public void ShowStyleSwitchPanel()
    {
        if (styleSwitchPanel != null) styleSwitchPanel.SetActive(!styleSwitchPanel.activeSelf);
    }
}

