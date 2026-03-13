# 脚本使用说明

## 快速开始

### 1. 场景设置
在Unity场景中创建以下GameObject并挂载对应脚本：

```
MainScene
├── GameManager (GameManager.cs)
├── BuildingManager (BuildingManager.cs)
├── ManagementManager (ManagementManager.cs)
├── AIManager (AIManager.cs)
├── TaskManager (TaskManager.cs)
├── BuildingStyleDatabase (BuildingStyleDatabase.cs)
├── UIManager (UIManager.cs)
├── Initializer (Initializer.cs)
├── GroundPlane (GroundPlane.cs)
└── Main Camera (CameraController.cs)
```

### 2. 配置步骤

#### GameManager配置
- 设置`Stable Diffusion API Key`（可选）
- 设置`ChatGPT API Key`（必需，用于文化解说和经营建议）
- 设置`ChatGPT API Url`（默认使用OpenAI官方API）

#### BuildingManager配置
- 创建建筑构件预制体
- 将预制体添加到`componentPrefabs`列表
- 设置`buildingArea`（建造区域的Transform）

#### BuildingStyleDatabase配置
- 创建`BuildingStyleData` ScriptableObject资源
- 配置每种民居风格的数据
- 添加到`styleDataList`

#### UIManager配置
- 创建UI Canvas
- 设置各个UI面板的引用
- 创建UI预制体（按钮、列表项等）

### 3. 运行游戏

1. 点击Play按钮
2. 游戏会自动初始化
3. 默认解锁江南水乡风格
4. 开始建造和经营！

## 脚本依赖关系

```
GameManager (核心)
  ├── BuildingManager (建造)
  ├── ManagementManager (经营)
  ├── AIManager (AI功能)
  ├── TaskManager (任务)
  └── UIManager (UI)

BuildingStyleDatabase (数据)
  └── BuildingManager
  └── ManagementManager
  └── TaskManager
```

## 主要API

### GameManager
```csharp
// 资源管理
AddGold(int amount)
SpendGold(int amount) -> bool
AddMaterial(string type, int amount)
SpendMaterial(string type, int amount) -> bool

// 风格解锁
UnlockBuildingStyle(BuildingStyle style)
IsStyleUnlocked(BuildingStyle style) -> bool

// 数据保存
SaveGameData()
LoadGameData()
```

### BuildingManager
```csharp
// 构件操作
SelectComponent(string componentId)
PlaceComponent() -> bool
ClearAllComponents()

// AI生成
GenerateComponentWithAI(string keyword, BuildingStyle style, Action<GameObject> callback)
GenerateWholeBuildingWithAI(string keyword, BuildingStyle style, Action<List<GameObject>> callback)

// 风格切换
SwitchBuildingStyle(BuildingStyle style)
```

### ManagementManager
```csharp
// 游客管理
ReceiveVisitor(VisitorType type)
MatchVisitorWithAI()

// 满意度
CalculateSatisfaction() -> float

// 任务
CompleteFolkTask(string taskId)

// 建议
GetManagementAdvice(Action<string> callback)
```

### AIManager
```csharp
// 生成
GenerateBuildingComponent(string keyword, BuildingStyle style, Action<GameObject> callback)
GenerateWholeBuilding(string keyword, BuildingStyle style, Action<List<GameObject>> callback)

// 文化解说
GetCulturalDescription(string name, string baseDesc, Action<string> callback)

// 经营建议
GetManagementAdvice(BuildingStyle style, float satisfaction, int visitorCount, Action<string> callback)

// 游客推荐
RecommendVisitor(BuildingStyle style, Action<VisitorType> callback)
```

### TaskManager
```csharp
// 任务
CheckTaskCompletion(string taskId)

// 成就
CheckAchievements()
```

## 事件系统

### GameManager事件
- `OnGoldChanged(int gold)`
- `OnMaterialsChanged(Dictionary<string, int> materials)`
- `OnSatisfactionChanged(float satisfaction)`
- `OnBuildingStyleUnlocked(BuildingStyle style)`

### ManagementManager事件
- `OnVisitorArrived(Visitor visitor)`
- `OnVisitorLeft(Visitor visitor)`
- `OnSatisfactionChanged(float satisfaction)`

### TaskManager事件
- `OnTaskCompleted(TaskData task)`
- `OnAchievementUnlocked(AchievementData achievement)`

## 数据类

### GameData
存储所有游戏数据，包括金币、材料、解锁内容等。

### BuildingStyleData
ScriptableObject，配置民居风格的所有数据。

### Visitor
游客数据，包含类型、到达时间、满意度等。

### TaskData
任务数据，包含ID、名称、奖励、解锁内容等。

### AchievementData
成就数据，包含ID、名称、类型、奖励等。

## 调试技巧

1. **查看日志**: 所有重要操作都有Debug.Log输出
2. **检查单例**: 确保所有Manager都是单例且正确初始化
3. **验证数据**: 使用GameManager.SaveGameData()保存后检查PlayerPrefs
4. **测试AI**: 先测试API连接，再测试具体功能
5. **UI调试**: 检查UIManager的事件绑定和UI引用

## 常见问题

### Q: 游戏数据没有保存？
A: 检查GameManager.SaveGameData()是否被调用，PlayerPrefs是否正常工作。

### Q: AI功能不工作？
A: 检查API密钥是否正确配置，网络连接是否正常，API调用是否有错误日志。

### Q: UI不显示？
A: 检查UIManager的UI引用是否正确设置，Canvas是否正确配置。

### Q: 构件无法放置？
A: 检查资源是否足够，BuildingComponent.CanPlace()是否返回true。

### Q: 任务无法完成？
A: 检查任务ID是否正确，TaskManager.CheckTaskCompletion()是否被调用。

