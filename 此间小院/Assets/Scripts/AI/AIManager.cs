using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// AI管理器，负责AI功能集成（构件生成、经营建议、文化解说）
/// </summary>
public class AIManager : MonoBehaviour
{
    public static AIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 生成建筑构件（使用Stable Diffusion API）
    /// </summary>
    public void GenerateBuildingComponent(string keyword, BuildingStyle style, Action<GameObject> onGenerated)
    {
        // 构建提示词
        string prompt = BuildComponentPrompt(keyword, style);
        
        // 调用Stable Diffusion API
        StartCoroutine(CallStableDiffusionAPI(prompt, (texture) =>
        {
            if (texture != null)
            {
                // 创建构件GameObject
                GameObject component = CreateComponentFromTexture(texture, keyword, style);
                onGenerated?.Invoke(component);
            }
            else
            {
                // API调用失败，使用默认构件
                onGenerated?.Invoke(CreateDefaultComponent(keyword, style));
            }
        }));
    }

    /// <summary>
    /// 生成整院（使用Stable Diffusion API）
    /// </summary>
    public void GenerateWholeBuilding(string keyword, BuildingStyle style, Action<List<GameObject>> onGenerated)
    {
        string prompt = BuildWholeBuildingPrompt(keyword, style);
        
        StartCoroutine(CallStableDiffusionAPI(prompt, (texture) =>
        {
            if (texture != null)
            {
                // 解析整院，创建多个构件
                List<GameObject> components = CreateBuildingFromTexture(texture, keyword, style);
                onGenerated?.Invoke(components);
            }
            else
            {
                onGenerated?.Invoke(new List<GameObject>());
            }
        }));
    }

    /// <summary>
    /// 获取文化解说（使用ChatGPT API）
    /// </summary>
    public void GetCulturalDescription(string componentName, string baseDescription, Action<string> onDescriptionReceived)
    {
        string prompt = $"请用简洁有趣的方式介绍{componentName}的建筑文化知识。基础信息：{baseDescription}。要求：200字以内，通俗易懂，突出文化特色。";
        
        StartCoroutine(CallChatGPTAPI(prompt, (response) =>
        {
            if (!string.IsNullOrEmpty(response))
            {
                onDescriptionReceived?.Invoke(response);
            }
            else
            {
                onDescriptionReceived?.Invoke(baseDescription);
            }
        }));
    }

    /// <summary>
    /// 获取经营建议（使用ChatGPT API）
    /// </summary>
    public void GetManagementAdvice(BuildingStyle style, float satisfaction, int visitorCount, Action<string> onAdviceReceived)
    {
        string styleName = GetStyleName(style);
        string prompt = $"我经营一家{styleName}民宿，当前游客满意度{satisfaction}分，接待了{visitorCount}位游客。请给出3条具体的经营优化建议，每条建议50字以内，要实用可操作。";
        
        StartCoroutine(CallChatGPTAPI(prompt, (response) =>
        {
            if (!string.IsNullOrEmpty(response))
            {
                onAdviceReceived?.Invoke(response);
            }
            else
            {
                onAdviceReceived?.Invoke("建议完善民宿设施，提升游客体验。");
            }
        }));
    }

    /// <summary>
    /// 推荐游客类型（使用ChatGPT API）
    /// </summary>
    public void RecommendVisitor(BuildingStyle style, Action<VisitorType> onVisitorRecommended)
    {
        string styleName = GetStyleName(style);
        string prompt = $"我的民宿是{styleName}风格，请推荐一个最适合的游客类型。只返回游客类型名称，如：文艺游客、摄影爱好者、家庭游客等。";
        
        StartCoroutine(CallChatGPTAPI(prompt, (response) =>
        {
            // 解析返回的游客类型
            VisitorType recommendedType = ParseVisitorType(response);
            onVisitorRecommended?.Invoke(recommendedType);
        }));
    }

    /// <summary>
    /// 调用Stable Diffusion API
    /// </summary>
    private IEnumerator CallStableDiffusionAPI(string prompt, Action<Texture2D> onTextureReceived)
    {
        // 注意：这里需要根据实际的Stable Diffusion API接口进行调整
        // 示例使用Hugging Face API或本地部署的API
        
        string apiKey = GameManager.Instance?.GetStableDiffusionAPIKey();
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogWarning("Stable Diffusion API密钥未配置，使用默认构件");
            onTextureReceived?.Invoke(null);
            yield break;
        }

        // 构建请求 - 使用JSON格式
        string url = "https://api-inference.huggingface.co/models/stabilityai/stable-diffusion-2-1";
        
        // 构建JSON请求体
        string jsonBody = $"{{\"inputs\":\"{prompt}\"}}";
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                // 解析返回的图片
                Texture2D texture = new Texture2D(2, 2);
                if (texture.LoadImage(request.downloadHandler.data))
                {
                    onTextureReceived?.Invoke(texture);
                }
                else
                {
                    Debug.LogError("无法解析图片数据");
                    onTextureReceived?.Invoke(null);
                }
            }
            else
            {
                Debug.LogError($"Stable Diffusion API调用失败: {request.error}");
                onTextureReceived?.Invoke(null);
            }
        }
    }

    /// <summary>
    /// 调用ChatGPT API
    /// </summary>
    private IEnumerator CallChatGPTAPI(string prompt, Action<string> onResponseReceived)
    {
        string apiKey = GameManager.Instance?.GetChatGPTAPIKey();
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogWarning("ChatGPT API密钥未配置，使用默认回复");
            onResponseReceived?.Invoke("");
            yield break;
        }

        string url = GameManager.Instance?.GetChatGPTAPIUrl();
        
        // 构建请求体
        ChatGPTRequest requestBody = new ChatGPTRequest
        {
            model = "gpt-3.5-turbo",
            messages = new List<ChatGPTMessage>
            {
                new ChatGPTMessage { role = "user", content = prompt }
            },
            max_tokens = 200
        };

        string jsonBody = JsonUtility.ToJson(requestBody);
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ChatGPTResponse response = JsonUtility.FromJson<ChatGPTResponse>(request.downloadHandler.text);
                if (response.choices != null && response.choices.Count > 0)
                {
                    string content = response.choices[0].message.content;
                    onResponseReceived?.Invoke(content);
                }
                else
                {
                    onResponseReceived?.Invoke("");
                }
            }
            else
            {
                Debug.LogError($"ChatGPT API调用失败: {request.error}");
                onResponseReceived?.Invoke("");
            }
        }
    }

    // 辅助方法
    private string BuildComponentPrompt(string keyword, BuildingStyle style)
    {
        string styleName = GetStyleName(style);
        return $"{styleName} {keyword}, traditional Chinese architecture, game asset, low poly, clean style";
    }

    private string BuildWholeBuildingPrompt(string keyword, BuildingStyle style)
    {
        string styleName = GetStyleName(style);
        return $"{styleName} traditional Chinese courtyard house, {keyword}, complete building, game asset, low poly, isometric view";
    }

    private string GetStyleName(BuildingStyle style)
    {
        switch (style)
        {
            case BuildingStyle.Jiangnan: return "江南水乡";
            case BuildingStyle.HakkaTulou: return "福建客家土楼";
            case BuildingStyle.Siheyuan: return "北方四合院";
            case BuildingStyle.Diaojiaolou: return "云南吊脚楼";
            case BuildingStyle.MongolianYurt: return "蒙古族蒙古包";
            case BuildingStyle.HainanBoatHouse: return "海南船型屋";
            default: return "传统民居";
        }
    }

    private VisitorType ParseVisitorType(string response)
    {
        // 简单的文本匹配
        if (response.Contains("文艺")) return VisitorType.LiteraryTourist;
        if (response.Contains("摄影")) return VisitorType.PhotographyEnthusiast;
        if (response.Contains("家庭")) return VisitorType.FamilyTourist;
        if (response.Contains("民俗")) return VisitorType.FolkResearcher;
        if (response.Contains("非遗")) return VisitorType.IntangibleHeritageLover;
        if (response.Contains("老年")) return VisitorType.ElderlyTourist;
        if (response.Contains("背包")) return VisitorType.Backpacker;
        if (response.Contains("民族")) return VisitorType.EthnicCultureLover;
        if (response.Contains("户外")) return VisitorType.OutdoorTourist;
        if (response.Contains("亲子")) return VisitorType.ParentChildTourist;
        if (response.Contains("海岛")) return VisitorType.IslandTourist;
        if (response.Contains("文创")) return VisitorType.CulturalCreativeLover;
        
        return VisitorType.LiteraryTourist; // 默认
    }

    private GameObject CreateComponentFromTexture(Texture2D texture, string keyword, BuildingStyle style)
    {
        // 创建基础GameObject
        GameObject component = GameObject.CreatePrimitive(PrimitiveType.Cube);
        component.name = keyword;
        
        // 应用贴图
        Renderer renderer = component.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.mainTexture = texture;
        renderer.material = mat;

        // 添加BuildingComponent组件
        BuildingComponent buildingComp = component.AddComponent<BuildingComponent>();
        buildingComp.componentName = keyword;
        buildingComp.componentId = System.Guid.NewGuid().ToString();
        buildingComp.compatibleStyle = style;

        return component;
    }

    private GameObject CreateDefaultComponent(string keyword, BuildingStyle style)
    {
        GameObject component = GameObject.CreatePrimitive(PrimitiveType.Cube);
        component.name = keyword;
        
        BuildingComponent buildingComp = component.AddComponent<BuildingComponent>();
        buildingComp.componentName = keyword;
        buildingComp.componentId = System.Guid.NewGuid().ToString();
        buildingComp.compatibleStyle = style;

        return component;
    }

    private List<GameObject> CreateBuildingFromTexture(Texture2D texture, string keyword, BuildingStyle style)
    {
        // 简化实现：从整院贴图创建多个基础构件
        List<GameObject> components = new List<GameObject>();
        
        // 创建主建筑
        GameObject mainBuilding = CreateComponentFromTexture(texture, $"{keyword}_主建筑", style);
        components.Add(mainBuilding);

        // 可以添加更多解析逻辑
        return components;
    }
}

// ChatGPT API请求/响应数据结构
[Serializable]
public class ChatGPTRequest
{
    public string model;
    public List<ChatGPTMessage> messages;
    public int max_tokens;
}

[Serializable]
public class ChatGPTMessage
{
    public string role;
    public string content;
}

[Serializable]
public class ChatGPTResponse
{
    public List<ChatGPTChoice> choices;
}

[Serializable]
public class ChatGPTChoice
{
    public ChatGPTMessage message;
}

