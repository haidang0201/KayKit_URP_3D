using System.Collections.Generic;
using UnityEngine;

public class GridSystem : MonoBehaviour
{
    public GameObject objectToPlace;
    public float gridSize = 1f;

    private GameObject ghostObject;
    private float currentRotation = 0f;

    // Tránh lỗi float
    private HashSet<Vector3Int> occupiedPositions = new HashSet<Vector3Int>();

    void Start()
    {
        CreateGhostObject();
    }

    void Update()
    {
        UpdateGhostPosition();

        // Xoay bằng phím R
        if (Input.GetKeyDown(KeyCode.R))
        {
            RotateObject();
        }

        // Click chuột để đặt
        if (Input.GetMouseButtonDown(0))
        {
            PlaceObject();
        }
    }

    void CreateGhostObject()
    {
        ghostObject = Instantiate(objectToPlace);

        // Tắt collider
        Collider col = ghostObject.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }

        Renderer[] renderers = ghostObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            Material mat = renderer.material;

            // Làm trong suốt
            Color color = mat.color;
            color.a = 0.5f;
            mat.color = color;

            // Transparent (Standard Shader)
            mat.SetFloat("_Mode", 2);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);

            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

            mat.renderQueue = 3000;
        }
    }

    void UpdateGhostPosition()
    {
        if (ghostObject == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 point = hit.point;

            // Snap grid
            Vector3 snappedPosition = new Vector3(
                Mathf.Round(point.x / gridSize) * gridSize,
                Mathf.Round(point.y / gridSize) * gridSize,
                Mathf.Round(point.z / gridSize) * gridSize
            );

            ghostObject.transform.position = snappedPosition;

            // Áp dụng rotation hiện tại
            ghostObject.transform.rotation = Quaternion.Euler(0, currentRotation, 0);

            Vector3Int gridPos = Vector3Int.RoundToInt(snappedPosition);

            if (occupiedPositions.Contains(gridPos))
            {
                SetGhostColor(Color.red); // không hợp lệ
            }
            else
            {
                SetGhostColor(Color.green); // hợp lệ
            }
        }
    }

    void RotateObject()
    {
        currentRotation += 45f;

        if (currentRotation >= 360f)
            currentRotation = 0f;

        if (ghostObject != null)
        {
            ghostObject.transform.rotation = Quaternion.Euler(0, currentRotation, 0);
        }
    }

    void SetGhostColor(Color color)
    {
        if (ghostObject == null) return;

        Renderer[] renderers = ghostObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null) continue;

            Material mat = renderer.material;

            if (mat.HasProperty("_Color"))
            {
                mat.color = color;
            }
        }
    }

    void PlaceObject()
    {
        if (ghostObject == null) return;

        Vector3 position = ghostObject.transform.position;
        Vector3Int gridPos = Vector3Int.RoundToInt(position);

        if (!occupiedPositions.Contains(gridPos))
        {
            Instantiate(
                objectToPlace,
                position,
                Quaternion.Euler(0, currentRotation, 0)
            );

            occupiedPositions.Add(gridPos);
        }
    }
}