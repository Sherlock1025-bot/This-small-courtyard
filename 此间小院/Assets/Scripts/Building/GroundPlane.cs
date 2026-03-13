using UnityEngine;

/// <summary>
/// 地面平面，用于建造区域
/// </summary>
public class GroundPlane : MonoBehaviour
{
    [Header("地面设置")]
    public float planeSize = 50f;
    public Material groundMaterial;

    private void Start()
    {
        CreateGroundPlane();
    }

    private void CreateGroundPlane()
    {
        // 创建地面网格
        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name = "Ground";
        plane.transform.SetParent(transform);
        plane.transform.localPosition = Vector3.zero;
        plane.transform.localScale = Vector3.one * (planeSize / 10f);
        plane.layer = LayerMask.NameToLayer("Ground");

        if (groundMaterial != null)
        {
            plane.GetComponent<Renderer>().material = groundMaterial;
        }
        else
        {
            // 创建默认材质
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.5f, 0.7f, 0.5f); // 绿色地面
            plane.GetComponent<Renderer>().material = mat;
        }
    }
}

