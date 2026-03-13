using UnityEngine;

/// <summary>
/// 建筑构件基类，可拖拽、旋转、缩放
/// </summary>
public class BuildingComponent : MonoBehaviour
{
    [Header("构件信息")]
    public string componentName;
    public string componentId;
    public BuildingStyle compatibleStyle; // 兼容的民居风格
    public string culturalDescription; // 文化描述

    [Header("建造属性")]
    public int goldCost = 100;
    public Dictionary<string, int> materialCost = new Dictionary<string, int>(); // 材料消耗

    [Header("交互")]
    public bool canDrag = true;
    public bool canRotate = true;
    public bool canScale = true;

    private bool isDragging = false;
    private bool isRotating = false;
    private bool isScaling = false;
    private Vector3 lastMousePosition;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }
    }

    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;
        }
        else if (Input.GetMouseButtonDown(1))
        {
            // 右键显示文化解说
            ShowCulturalDescription();
        }
    }

    private void OnMouseDrag()
    {
        if (isDragging && canDrag)
        {
            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;
            Vector3 worldDelta = mainCamera.ScreenToWorldPoint(new Vector3(mouseDelta.x, mouseDelta.y, transform.position.z));
            transform.position += worldDelta;
            lastMousePosition = Input.mousePosition;
        }
    }

    private void OnMouseUp()
    {
        isDragging = false;
        isRotating = false;
        isScaling = false;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.R) && isDragging && canRotate)
        {
            float rotationSpeed = 90f * Time.deltaTime;
            transform.Rotate(0, rotationSpeed, 0);
        }

        if (Input.GetKey(KeyCode.S) && isDragging && canScale)
        {
            float scaleSpeed = 0.1f * Time.deltaTime;
            transform.localScale += Vector3.one * scaleSpeed;
        }
    }

    /// <summary>
    /// 显示文化解说
    /// </summary>
    private void ShowCulturalDescription()
    {
        if (!string.IsNullOrEmpty(culturalDescription))
        {
            // 触发AI文化解说
            AIManager.Instance?.GetCulturalDescription(componentName, culturalDescription, (description) =>
            {
                UIManager.Instance?.ShowCulturalInfo(componentName, description);
            });
        }
    }

    /// <summary>
    /// 检查是否可以放置
    /// </summary>
    public bool CanPlace()
    {
        // 检查资源是否足够
        if (GameManager.Instance != null)
        {
            if (!GameManager.Instance.SpendGold(goldCost))
            {
                return false;
            }

            foreach (var material in materialCost)
            {
                if (!GameManager.Instance.SpendMaterial(material.Key, material.Value))
                {
                    // 回退金币
                    GameManager.Instance.AddGold(goldCost);
                    return false;
                }
            }
        }
        return true;
    }
}

