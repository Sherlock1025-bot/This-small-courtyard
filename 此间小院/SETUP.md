# 此间小院 - 项目设置指南

## 环境要求
- Unity 2021.3 LTS 或更高版本
- .NET Framework 4.x
- TextMeshPro（Unity内置）

## 项目设置步骤

### 1. 导入项目
1. 使用Unity Hub打开项目
2. 选择Unity 2021.3 LTS版本
3. 等待Unity导入所有资源

### 2. 安装必要资源
项目会自动导入TextMeshPro，如果没有，请通过Window > TextMeshPro > Import TMP Essential Resources安装。

### 3. 配置AI API密钥
1. 打开场景 `Assets/Scenes/MainScene.unity`
2. 在Hierarchy中找到GameManager对象
3. 在Inspector中配置：
   - `Stable Diffusion API Key`: 你的Stable Diffusion API密钥（可选，用于AI生成构件）
   - `ChatGPT API Key`: 你的OpenAI API密钥（用于文化解说和经营建议）
   - `ChatGPT API Url`: 默认使用OpenAI官方API，如需使用代理可修改

### 4. 创建民居风格配置
1. 在Unity编辑器中，右键点击 `Assets/ScriptableObjects/BuildingStyles/` 文件夹
2. 选择 `Create > Game > BuildingStyleData`
3. 为每个民居风格创建配置：
   - 江南水乡民居
   - 福建客家土楼
   - 北方四合院
   - 云南吊脚楼
   - 蒙古族蒙古包
   - 海南船型屋

或者使用编辑器脚本：
1. 在场景中找到BuildingStyleConfig对象
2. 在Inspector中点击"创建所有默认风格配置"按钮

### 5. 设置场景
1. 打开 `Assets/Scenes/MainScene.unity`
2. 确保场景中包含以下GameObject：
   - GameManager（挂载GameManager脚本）
   - BuildingManager（挂载BuildingManager脚本）
   - ManagementManager（挂载ManagementManager脚本）
   - AIManager（挂载AIManager脚本）
   - TaskManager（挂载TaskManager脚本）
   - UIManager（挂载UIManager脚本）
   - BuildingStyleDatabase（挂载BuildingStyleDatabase脚本）
   - Camera（挂载CameraController脚本）

### 6. 创建UI预制体
需要在Unity编辑器中创建以下UI预制体：
- ComponentButtonPrefab（构件选择按钮）
- VisitorInfoPrefab（游客信息显示）
- TaskItemPrefab（任务列表项）
- AchievementItemPrefab（成就列表项）
- CultureItemPrefab（文化知识项）
- StyleButtonPrefab（风格切换按钮）

### 7. 创建建筑构件预制体
1. 创建基础建筑构件GameObject
2. 添加BuildingComponent脚本
3. 配置构件属性（名称、ID、成本等）
4. 将预制体添加到BuildingManager的componentPrefabs列表

### 8. 运行游戏
1. 点击Play按钮
2. 游戏会自动加载，默认解锁江南水乡风格
3. 开始建造和经营你的传统民居民宿！

## 功能说明

### 建造系统
- 点击构件按钮选择构件
- 拖拽放置构件
- 右键点击构件查看文化解说
- 使用AI生成构件或整院

### 经营系统
- 点击"接待游客"按钮接待游客
- 使用AI匹配游客获得更好的奖励
- 完成民俗任务获取资源
- 查看经营建议优化民宿

### 任务系统
- 完成新手任务解锁基础功能
- 完成进阶任务解锁新民居风格
- 完成挑战任务获得丰厚奖励

### 成就系统
- 建造成就：解锁全部民居、AI生成构件等
- 经营成就：接待游客、满意度达标等
- 文化成就：解锁文化知识、完成民俗任务等

## 注意事项
1. AI功能需要网络连接和有效的API密钥
2. 游戏数据保存在PlayerPrefs中，删除会重置进度
3. 建议在PC端运行，已优化鼠标和键盘操作
4. 首次运行会自动创建默认游戏数据

## 开发建议
1. 可以先不使用AI功能，使用默认构件进行开发测试
2. 逐步添加建筑构件预制体，丰富建造内容
3. 根据实际需求调整资源数值和任务难度
4. 可以扩展更多民居风格和民俗任务

