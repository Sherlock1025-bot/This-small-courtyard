using UnityEngine;

/// <summary>
/// 拖拽放置处理器，处理构件的拖拽和放置
/// </summary>
public class DragAndDropHandler : MonoBehaviour
{
    private BuildingComponent selectedComponent;
    private Camera mainCamera;
    private LayerMask groundLayer;

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }
        groundLayer = LayerMask.GetMask("Ground");
    }

    private void Update()
    {
        HandleMouseInput();
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                BuildingComponent component = hit.collider.GetComponent<BuildingComponent>();
                if (component != null)
                {
                    selectedComponent = component;
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (selectedComponent != null)
            {
                // 尝试放置构件
                if (BuildingManager.Instance != null)
                {
                    BuildingManager.Instance.PlaceComponent();
                }
                selectedComponent = null;
            }
        }

        // 右键取消选择
        if (Input.GetMouseButtonDown(1))
        {
            selectedComponent = null;
            if (BuildingManager.Instance != null && BuildingManager.Instance.previewObject != null)
            {
                Destroy(BuildingManager.Instance.previewObject);
            }
        }
    }
}

