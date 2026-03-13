using UnityEngine;

/// <summary>
/// 相机控制器，支持建造和经营视角切换
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("相机设置")]
    public float moveSpeed = 10f;
    public float rotateSpeed = 100f;
    public float zoomSpeed = 10f;
    public float minZoom = 5f;
    public float maxZoom = 50f;

    [Header("视角模式")]
    public ViewMode currentViewMode = ViewMode.Building;

    private Camera cam;
    private Vector3 lastMousePosition;
    private bool isRotating = false;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleZoom();
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    private void HandleRotation()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isRotating = true;
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            isRotating = false;
        }

        if (isRotating)
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            transform.RotateAround(transform.position, Vector3.up, delta.x * rotateSpeed * Time.deltaTime);
            transform.RotateAround(transform.position, transform.right, -delta.y * rotateSpeed * Time.deltaTime);
            lastMousePosition = Input.mousePosition;
        }
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            float zoom = cam.fieldOfView - scroll * zoomSpeed;
            cam.fieldOfView = Mathf.Clamp(zoom, minZoom, maxZoom);
        }
    }

    /// <summary>
    /// 切换到建造视角
    /// </summary>
    public void SwitchToBuildingView()
    {
        currentViewMode = ViewMode.Building;
        // 设置建造视角位置和角度
        transform.position = new Vector3(0, 15, -10);
        transform.rotation = Quaternion.Euler(45, 0, 0);
    }

    /// <summary>
    /// 切换到经营视角
    /// </summary>
    public void SwitchToManagementView()
    {
        currentViewMode = ViewMode.Management;
        // 设置经营视角位置和角度（更接近地面）
        transform.position = new Vector3(0, 5, -8);
        transform.rotation = Quaternion.Euler(20, 0, 0);
    }
}

/// <summary>
/// 视角模式
/// </summary>
public enum ViewMode
{
    Building,    // 建造视角
    Management   // 经营视角
}

