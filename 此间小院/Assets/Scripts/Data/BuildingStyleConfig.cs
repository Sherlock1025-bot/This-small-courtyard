using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 民居风格配置初始化脚本，在编辑器中创建配置数据
/// </summary>
public class BuildingStyleConfig : MonoBehaviour
{
    [ContextMenu("创建默认风格配置")]
    public void CreateDefaultStyleConfigs()
    {
        // 这个方法可以在Unity编辑器中右键调用，用于创建默认的ScriptableObject配置
        Debug.Log("请在Unity编辑器中手动创建BuildingStyleData ScriptableObject资源");
    }
}

/// <summary>
/// 默认风格数据创建器（编辑器脚本）
/// </summary>
#if UNITY_EDITOR
using UnityEditor;

[CustomEditor(typeof(BuildingStyleConfig))]
public class BuildingStyleConfigEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("创建所有默认风格配置"))
        {
            CreateAllStyleConfigs();
        }
    }

    private void CreateAllStyleConfigs()
    {
        // 创建江南水乡配置
        CreateStyleConfig(BuildingStyle.Jiangnan, "江南水乡民居", 
            new List<string> { "青瓦白墙", "坡屋顶", "木窗", "天井", "流水景观" },
            "临水茶歇、江南手作体验",
            new List<VisitorType> { VisitorType.LiteraryTourist, VisitorType.PhotographyEnthusiast });

        // 创建福建土楼配置
        CreateStyleConfig(BuildingStyle.HakkaTulou, "福建客家土楼",
            new List<string> { "圆形主体", "夯土墙体", "环形走廊", "合院布局" },
            "客家围屋生活体验、客家美食制作",
            new List<VisitorType> { VisitorType.FolkResearcher, VisitorType.FamilyTourist });

        // 创建四合院配置
        CreateStyleConfig(BuildingStyle.Siheyuan, "北方四合院",
            new List<string> { "方正院落", "垂花门", "抄手游廊", "青砖灰瓦" },
            "京味茶话、四合院戏曲体验",
            new List<VisitorType> { VisitorType.IntangibleHeritageLover, VisitorType.ElderlyTourist });

        // 创建吊脚楼配置
        CreateStyleConfig(BuildingStyle.Diaojiaolou, "云南吊脚楼",
            new List<string> { "木质结构", "悬空楼层", "雕花门窗", "竹林景观" },
            "傣味美食、民族歌舞体验",
            new List<VisitorType> { VisitorType.Backpacker, VisitorType.EthnicCultureLover });

        // 创建蒙古包配置
        CreateStyleConfig(BuildingStyle.MongolianYurt, "蒙古族蒙古包",
            new List<string> { "圆形毡包", "木质哈那架", "陶脑天窗", "草原布局" },
            "草原奶茶、骑马射箭体验",
            new List<VisitorType> { VisitorType.OutdoorTourist, VisitorType.ParentChildTourist });

        // 创建船型屋配置
        CreateStyleConfig(BuildingStyle.HainanBoatHouse, "海南船型屋",
            new List<string> { "竹木结构", "船形屋顶", "架空地板", "椰林景观" },
            "海岛渔获、黎锦制作体验",
            new List<VisitorType> { VisitorType.IslandTourist, VisitorType.CulturalCreativeLover });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("所有风格配置创建完成！");
    }

    private void CreateStyleConfig(BuildingStyle style, string styleName, 
        List<string> features, string highlight, List<VisitorType> visitors)
    {
        BuildingStyleData data = ScriptableObject.CreateInstance<BuildingStyleData>();
        data.style = style;
        data.styleName = styleName;
        data.buildingFeatures = features;
        data.managementHighlight = highlight;
        data.exclusiveVisitors = visitors;
        data.unlockCost = 5000;

        string path = $"Assets/ScriptableObjects/BuildingStyles/{styleName}.asset";
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        AssetDatabase.CreateAsset(data, path);
    }
}
#endif

