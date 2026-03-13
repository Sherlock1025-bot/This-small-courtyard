# 此间小院 - 项目结构说明

## 项目概述
《此间小院》是一款以中国传统民族民居为核心，融合AI辅助创作、轻量化建造+民宿经营与文化科普的休闲交互游戏。

## 项目结构

```
此间小院/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/                    # 核心系统
│   │   │   ├── GameManager.cs       # 游戏管理器（资源、数据、保存/加载）
│   │   │   ├── BuildingStyleData.cs # 民居风格数据配置
│   │   │   ├── GameDataSerializer.cs # 数据序列化辅助
│   │   │   ├── Initializer.cs      # 游戏初始化器
│   │   │   └── SceneLoader.cs       # 场景加载器
│   │   ├── Building/                # 建造系统
│   │   │   ├── BuildingComponent.cs # 建筑构件基类
│   │   │   ├── BuildingManager.cs   # 建造管理器
│   │   │   ├── BuildingStyleDatabase.cs # 风格数据库
│   │   │   ├── DragAndDropHandler.cs # 拖拽处理器
│   │   │   └── GroundPlane.cs      # 地面平面
│   │   ├── Management/              # 经营系统
│   │   │   └── ManagementManager.cs # 经营管理器
│   │   ├── AI/                      # AI功能模块
│   │   │   └── AIManager.cs        # AI管理器（生成、建议、解说）
│   │   ├── Task/                    # 任务系统
│   │   │   └── TaskManager.cs      # 任务管理器
│   │   ├── UI/                      # UI系统
│   │   │   ├── UIManager.cs        # UI管理器
│   │   │   ├── CameraController.cs # 相机控制器
│   │   │   └── SimpleUIHelper.cs   # UI辅助工具
│   │   └── Data/                    # 数据配置
│   │       └── BuildingStyleConfig.cs # 风格配置创建器
│   ├── Editor/                      # 编辑器脚本
│   │   └── BuildingStyleDataEditor.cs # 风格数据编辑器
│   ├── Scenes/                      # 场景文件
│   │   └── MainScene.unity         # 主场景
│   ├── Prefabs/                     # 预制体（需在Unity中创建）
│   │   ├── Buildings/              # 建筑构件预制体
│   │   └── UI/                     # UI预制体
│   ├── Materials/                   # 材质
│   ├── Textures/                    # 贴图
│   └── Audio/                       # 音效和音乐
├── ProjectSettings/                 # Unity项目设置
├── README.md                        # 项目说明
├── SETUP.md                         # 设置指南
└── PROJECT_STRUCTURE.md             # 项目结构说明（本文件）
```

## 核心系统说明

### 1. 核心系统 (Core)
- **GameManager**: 单例管理器，负责全局游戏状态、资源管理（金币、材料）、数据保存/加载
- **BuildingStyleData**: ScriptableObject配置，定义每种民居风格的数据
- **GameDataSerializer**: 处理Dictionary等复杂数据结构的序列化
- **Initializer**: 确保所有管理器正确初始化

### 2. 建造系统 (Building)
- **BuildingComponent**: 建筑构件基类，支持拖拽、旋转、缩放、文化解说
- **BuildingManager**: 管理构件选择、放置、AI生成、完整性检查
- **BuildingStyleDatabase**: 管理所有民居风格配置数据
- **DragAndDropHandler**: 处理鼠标拖拽和放置逻辑
- **GroundPlane**: 创建建造区域的地面

### 3. 经营系统 (Management)
- **ManagementManager**: 管理游客接待、满意度计算、资源获取、民俗任务完成

### 4. AI功能模块 (AI)
- **AIManager**: 集成Stable Diffusion和ChatGPT API
  - 构件/整院生成
  - 文化解说
  - 经营建议
  - 游客匹配推荐

### 5. 任务系统 (Task)
- **TaskManager**: 管理任务进度、成就解锁、奖励发放

### 6. UI系统 (UI)
- **UIManager**: 管理所有UI界面和交互
- **CameraController**: 支持建造/经营视角切换
- **SimpleUIHelper**: 快速创建UI元素的辅助工具

## 数据流程

### 游戏数据流
```
GameManager (单例)
  ├── GameData (游戏数据)
  │   ├── gold (金币)
  │   ├── materials (材料字典)
  │   ├── unlockedStyles (已解锁风格)
  │   ├── completedTasks (已完成任务)
  │   └── unlockedAchievements (已解锁成就)
  └── SaveGameData() / LoadGameData()
```

### 建造流程
```
玩家选择构件 → BuildingManager.SelectComponent()
  → 预览模式显示
  → 拖拽放置 → BuildingManager.PlaceComponent()
  → 检查资源 → BuildingComponent.CanPlace()
  → 扣除资源 → GameManager.SpendGold/Material()
  → 放置成功 → 检查完整性 → 更新满意度
```

### 经营流程
```
玩家点击接待 → ManagementManager.MatchVisitorWithAI()
  → AI推荐游客类型
  → 创建Visitor对象
  → 计算满意度 → ManagementManager.CalculateSatisfaction()
  → 发放奖励 → GameManager.AddGold()
  → 游客离开
```

### AI生成流程
```
玩家输入关键词 → AIManager.GenerateComponentWithAI()
  → 构建提示词
  → 调用Stable Diffusion API
  → 接收图片数据
  → 创建GameObject构件
  → 添加到BuildingManager
```

## 民居风格配置

每种民居风格需要配置以下内容：
- 基本信息：名称、描述、预览图
- 建造特色：特征列表、AI生成关键词
- 经营亮点：专属游客类型、民俗任务
- 解锁条件：所需金币、前置任务

## 扩展指南

### 添加新民居风格
1. 在`BuildingStyle`枚举中添加新风格
2. 创建`BuildingStyleData` ScriptableObject资源
3. 配置风格数据
4. 添加到`BuildingStyleDatabase.styleDataList`
5. 创建对应的建筑构件预制体

### 添加新任务
1. 在`TaskManager`的初始化方法中添加任务数据
2. 配置任务ID、名称、奖励、解锁内容
3. 实现任务完成检查逻辑

### 添加新成就
1. 在`TaskManager.allAchievements`中添加成就数据
2. 在`CheckAchievementCondition`中实现检查逻辑
3. 配置成就奖励和文化标语

## 注意事项

1. **单例模式**: 所有Manager都使用单例模式，确保全局唯一
2. **事件系统**: 使用C#事件实现系统间通信，降低耦合
3. **数据持久化**: 使用PlayerPrefs保存游戏数据，支持本地存储
4. **AI API**: 需要配置有效的API密钥才能使用AI功能
5. **预制体**: UI和建筑构件需要在Unity编辑器中创建预制体

## 开发建议

1. **先实现核心功能**: 建造和经营的基础功能
2. **逐步添加AI功能**: 可以先使用默认构件，后续集成AI
3. **丰富内容**: 逐步添加更多构件、任务、成就
4. **优化体验**: 根据测试反馈调整数值和交互
5. **文化准确性**: 确保民居风格和文化内容的准确性

