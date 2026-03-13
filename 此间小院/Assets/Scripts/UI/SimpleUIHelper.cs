using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 简单的UI辅助类，用于快速创建UI元素
/// </summary>
public static class SimpleUIHelper
{
    /// <summary>
    /// 创建按钮
    /// </summary>
    public static GameObject CreateButton(string name, string text, Transform parent)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);

        Image image = buttonObj.AddComponent<Image>();
        image.color = new Color(0.2f, 0.6f, 0.8f, 1f);

        Button button = buttonObj.AddComponent<Button>();

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI textComp = textObj.AddComponent<TextMeshProUGUI>();
        textComp.text = text;
        textComp.fontSize = 24;
        textComp.alignment = TextAlignmentOptions.Center;
        textComp.color = Color.white;

        RectTransform rect = buttonObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 50);

        return buttonObj;
    }

    /// <summary>
    /// 创建文本标签
    /// </summary>
    public static GameObject CreateLabel(string name, string text, Transform parent)
    {
        GameObject labelObj = new GameObject(name);
        labelObj.transform.SetParent(parent, false);

        TextMeshProUGUI textComp = labelObj.AddComponent<TextMeshProUGUI>();
        textComp.text = text;
        textComp.fontSize = 20;
        textComp.color = Color.black;

        RectTransform rect = labelObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300, 30);

        return labelObj;
    }

    /// <summary>
    /// 创建输入框
    /// </summary>
    public static GameObject CreateInputField(string name, string placeholder, Transform parent)
    {
        GameObject inputObj = new GameObject(name);
        inputObj.transform.SetParent(parent, false);

        Image image = inputObj.AddComponent<Image>();
        image.color = Color.white;

        InputField inputField = inputObj.AddComponent<InputField>();

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(inputObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 0);
        textRect.offsetMax = new Vector2(-10, 0);

        TextMeshProUGUI textComp = textObj.AddComponent<TextMeshProUGUI>();
        textComp.fontSize = 20;
        textComp.color = Color.black;
        inputField.textComponent = textComp;

        GameObject placeholderObj = new GameObject("Placeholder");
        placeholderObj.transform.SetParent(inputObj.transform, false);
        RectTransform placeholderRect = placeholderObj.AddComponent<RectTransform>();
        placeholderRect.anchorMin = Vector2.zero;
        placeholderRect.anchorMax = Vector2.one;
        placeholderRect.offsetMin = new Vector2(10, 0);
        placeholderRect.offsetMax = new Vector2(-10, 0);

        TextMeshProUGUI placeholderComp = placeholderObj.AddComponent<TextMeshProUGUI>();
        placeholderComp.text = placeholder;
        placeholderComp.fontSize = 20;
        placeholderComp.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        inputField.placeholder = placeholderComp;

        RectTransform rect = inputObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300, 40);

        return inputObj;
    }
}

