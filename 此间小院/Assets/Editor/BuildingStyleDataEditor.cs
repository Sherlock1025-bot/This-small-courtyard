#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// BuildingStyleData的自定义编辑器
/// </summary>
[CustomEditor(typeof(BuildingStyleData))]
public class BuildingStyleDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        BuildingStyleData data = (BuildingStyleData)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("AI生成关键词", EditorStyles.boldLabel);
        
        if (data.aiGenerationKeywords == null)
        {
            data.aiGenerationKeywords = new List<string>();
        }

        for (int i = 0; i < data.aiGenerationKeywords.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            data.aiGenerationKeywords[i] = EditorGUILayout.TextField($"关键词 {i + 1}", data.aiGenerationKeywords[i]);
            if (GUILayout.Button("删除", GUILayout.Width(60)))
            {
                data.aiGenerationKeywords.RemoveAt(i);
                break;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("添加关键词"))
        {
            data.aiGenerationKeywords.Add("");
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(data);
        }
    }
}
#endif

