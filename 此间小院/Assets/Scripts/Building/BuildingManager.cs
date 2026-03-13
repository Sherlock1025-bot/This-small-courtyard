using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 建造管理器，负责构件管理、建造操作、AI生成
/// </summary>
public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance { get; private set; }

    [Header("构件预制体")]
    public List<GameObject> componentPrefabs = new List<GameObject>();

    [Header("当前建造状态")]
    public BuildingStyle currentStyle = BuildingStyle.Jiangnan;
    public List<BuildingComponent> placedComponents = new List<BuildingComponent>();

    [Header("建造区域")]
    public Transform buildingArea;
    public LayerMask groundLayer;

    private BuildingComponent selectedComponent;
    private GameObject previewObject;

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

    /// <summary>
    /// 选择构件进行建造
    /// </summary>
    public void SelectComponent(string componentId)
    {
        GameObject prefab = componentPrefabs.Find(p => p.GetComponent<BuildingComponent>()?.componentId == componentId);
        if (prefab != null)
        {
            if (previewObject != null)
            {
                Destroy(previewObject);
            }

            previewObject = Instantiate(prefab);
            selectedComponent = previewObject.GetComponent<BuildingComponent>();
            
            // 设置为半透明预览
            SetPreviewMode(previewObject, true);
        }
    }

    /// <summary>
    /// 放置构件
    /// </summary>
    public bool PlaceComponent()
    {
        if (selectedComponent == null || previewObject == null)
            return false;

        if (!selectedComponent.CanPlace())
        {
            UIManager.Instance?.ShowMessage("资源不足，无法放置！");
            return false;
        }

        // 放置构件
        SetPreviewMode(previewObject, false);
        placedComponents.Add(selectedComponent);
        selectedComponent = null;
        previewObject = null;

        // 检查建造完整性
        CheckBuildingCompleteness();

        return true;
    }

    /// <summary>
    /// 使用AI生成构件
    /// </summary>
    public void GenerateComponentWithAI(string keyword, BuildingStyle style, System.Action<GameObject> onGenerated)
    {
        AIManager.Instance?.GenerateBuildingComponent(keyword, style, (component) =>
        {
            if (component != null)
            {
                // 创建生成的构件
                GameObject newComponent = Instantiate(component, buildingArea);
                BuildingComponent buildingComp = newComponent.GetComponent<BuildingComponent>();
                if (buildingComp != null)
                {
                    buildingComp.compatibleStyle = style;
                    SelectComponent(buildingComp.componentId);
                }
                onGenerated?.Invoke(newComponent);
            }
        });
    }

    /// <summary>
    /// 使用AI生成整院
    /// </summary>
    public void GenerateWholeBuildingWithAI(string keyword, BuildingStyle style, System.Action<List<GameObject>> onGenerated)
    {
        AIManager.Instance?.GenerateWholeBuilding(keyword, style, (components) =>
        {
            if (components != null && components.Count > 0)
            {
                foreach (var component in components)
                {
                    GameObject newComponent = Instantiate(component, buildingArea);
                    BuildingComponent buildingComp = newComponent.GetComponent<BuildingComponent>();
                    if (buildingComp != null)
                    {
                        buildingComp.compatibleStyle = style;
                        placedComponents.Add(buildingComp);
                    }
                }
                CheckBuildingCompleteness();
                onGenerated?.Invoke(components);
            }
        });
    }

    /// <summary>
    /// 检查建造完整性
    /// </summary>
    private void CheckBuildingCompleteness()
    {
        // 根据当前风格检查必需构件是否都已放置
        BuildingStyleData styleData = BuildingStyleDatabase.Instance?.GetStyleData(currentStyle);
        if (styleData != null)
        {
            // 实现完整性检查逻辑
            float completeness = CalculateCompleteness();
            GameManager.Instance?.gameData.currentSatisfaction = Mathf.Min(100f, completeness * 20f);
        }
    }

    /// <summary>
    /// 计算建造完整度
    /// </summary>
    private float CalculateCompleteness()
    {
        // 简化计算：根据已放置构件数量
        return Mathf.Clamp01(placedComponents.Count / 10f);
    }

    /// <summary>
    /// 设置预览模式
    /// </summary>
    private void SetPreviewMode(GameObject obj, bool isPreview)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (var renderer in renderers)
        {
            Material mat = renderer.material;
            if (isPreview)
            {
                Color color = mat.color;
                color.a = 0.5f;
                mat.color = color;
            }
            else
            {
                Color color = mat.color;
                color.a = 1f;
                mat.color = color;
            }
        }
    }

    /// <summary>
    /// 清除所有构件
    /// </summary>
    public void ClearAllComponents()
    {
        foreach (var component in placedComponents)
        {
            if (component != null)
            {
                Destroy(component.gameObject);
            }
        }
        placedComponents.Clear();
    }

    /// <summary>
    /// 切换民居风格
    /// </summary>
    public void SwitchBuildingStyle(BuildingStyle style)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsStyleUnlocked(style))
        {
            currentStyle = style;
            GameManager.Instance.gameData.currentBuildingStyle = style;
            ClearAllComponents();
        }
    }
}

