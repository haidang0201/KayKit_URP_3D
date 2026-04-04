using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class BuildingManager : MonoBehaviour
{
    [Header("Cấu hình")]
    public Transform buildingParent;
    public LayerMask groundLayer;
    public List<GameObject> buildingPrefabs;

    private GameObject pendingBuilding; // Nhà đang "trôi" theo chuột

    void Update()
    {
        if (pendingBuilding != null)
        {
            MoveWithMouse();

            // Click chuột trái để chốt vị trí xây
            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                Place();
            }

            // Click chuột phải để hủy bỏ
            if (Input.GetMouseButtonDown(1))
            {
                Destroy(pendingBuilding);
                pendingBuilding = null;
            }
        }
    }

    // Hàm này sẽ được UIManager gọi tới
    public void StartPlacementPreview(int index)
    {
        if (pendingBuilding != null) Destroy(pendingBuilding);

        if (index >= 0 && index < buildingPrefabs.Count)
        {
            pendingBuilding = Instantiate(buildingPrefabs[index]);
            pendingBuilding.tag = "Building";
        }
    }

    private void MoveWithMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            pendingBuilding.transform.position = hit.point;
        }
    }

    private void Place()
    {
        pendingBuilding.transform.SetParent(buildingParent);
        pendingBuilding = null;
        Debug.Log("Xây dựng hoàn tất!");
    }

    // Logic Save/Load gom về đây để dễ quản lý dữ liệu
    public void SaveGame()
    {
        SaveFileData data = new SaveFileData();
        foreach (Transform child in buildingParent)
        {
            data.allBuildings.Add(new BuildingData
            {
                prefabName = child.name.Replace("(Clone)", "").Trim(),
                posX = child.position.x,
                posY = child.position.y,
                posZ = child.position.z
            });
        }
        SaveManager.Instance.Save(data);
    }

    public void LoadGame()
    {
        SaveFileData data = SaveManager.Instance.Load();
        if (data == null) return;

        foreach (Transform child in buildingParent) Destroy(child.gameObject);

        foreach (var bData in data.allBuildings)
        {
            GameObject prefab = buildingPrefabs.Find(p => p.name == bData.prefabName);
            if (prefab != null)
            {
                Instantiate(prefab, new Vector3(bData.posX, bData.posY, bData.posZ), Quaternion.identity, buildingParent);
            }
        }
    }
}