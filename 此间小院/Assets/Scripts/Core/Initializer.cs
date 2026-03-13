using UnityEngine;

/// <summary>
/// 游戏初始化器，确保所有管理器正确初始化
/// </summary>
public class Initializer : MonoBehaviour
{
    [Header("管理器引用")]
    public GameManager gameManager;
    public BuildingManager buildingManager;
    public ManagementManager managementManager;
    public AIManager aiManager;
    public TaskManager taskManager;
    public UIManager uiManager;
    public BuildingStyleDatabase styleDatabase;
    public CameraController cameraController;

    private void Awake()
    {
        // 确保所有管理器都存在
        EnsureManagersExist();
    }

    private void EnsureManagersExist()
    {
        if (gameManager == null)
        {
            GameObject gmObj = new GameObject("GameManager");
            gameManager = gmObj.AddComponent<GameManager>();
        }

        if (buildingManager == null)
        {
            GameObject bmObj = new GameObject("BuildingManager");
            buildingManager = bmObj.AddComponent<BuildingManager>();
        }

        if (managementManager == null)
        {
            GameObject mmObj = new GameObject("ManagementManager");
            managementManager = mmObj.AddComponent<ManagementManager>();
        }

        if (aiManager == null)
        {
            GameObject aiObj = new GameObject("AIManager");
            aiManager = aiObj.AddComponent<AIManager>();
        }

        if (taskManager == null)
        {
            GameObject tmObj = new GameObject("TaskManager");
            taskManager = tmObj.AddComponent<TaskManager>();
        }

        if (styleDatabase == null)
        {
            GameObject sdObj = new GameObject("BuildingStyleDatabase");
            styleDatabase = sdObj.AddComponent<BuildingStyleDatabase>();
        }

        // UI和相机需要手动设置，这里只检查
        if (uiManager == null)
        {
            Debug.LogWarning("UIManager未找到，请确保场景中有UIManager对象");
        }

        if (cameraController == null)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cameraController = cam.GetComponent<CameraController>();
                if (cameraController == null)
                {
                    cameraController = cam.gameObject.AddComponent<CameraController>();
                }
            }
        }
    }
}

