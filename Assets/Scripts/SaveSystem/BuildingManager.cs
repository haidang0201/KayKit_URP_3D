using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class BuildingManager : MonoBehaviour
{
    [Header("Cấu hình hệ thống")]
    public Transform buildingParent; // Folder chứa các nhà đã xây
    public LayerMask groundLayer;    // Layer của mặt đất (Ground)
    public List<GameObject> buildingPrefabs; // Danh sách mẫu nhà/cây

    private GameObject pendingBuilding;    // Vật thể đang theo chuột
    private PlacementValidator validator; // Script kiểm tra va chạm

    void Update()
    {
        if (pendingBuilding == null) return;

        // 1. Di chuyển vật thể theo chuột
        MoveWithMouse();

        // 2. Xoay vật thể bằng phím R (90 độ mỗi lần nhấn)
        if (Input.GetKeyDown(KeyCode.R))
        {
            RotatePending();
        }

        // 3. Cập nhật màu sắc hiển thị (Xanh/Đỏ) liên tục
        if (validator != null)
        {
            validator.SetVisual(validator.CanPlace());
        }

        // 4. Xác nhận xây bằng Chuột Trái
        // Kiểm tra: Có vật thể + Vị trí hợp lệ + Không bấm đè lên UI
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            if (validator != null && validator.CanPlace())
            {
                Place();
            }
            else
            {
                Debug.LogWarning(" Vị trí bị vướng, không thể xây!");
            }
        }

        // 5. Hủy lệnh xây bằng Chuột Phải
        if (Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
        }
    }

    // --- HÀM ĐIỀU KHIỂN CHÍNH ---

    public void StartPlacement(int index)
    {
        if (pendingBuilding != null) Destroy(pendingBuilding);

        // Tạo vật thể mới từ danh sách mẫu
        pendingBuilding = Instantiate(buildingPrefabs[index]);
        pendingBuilding.name = buildingPrefabs[index].name;

        // Tự động gắn bộ kiểm tra va chạm
        validator = pendingBuilding.AddComponent<PlacementValidator>();

        // Bắt buộc có Rigidbody (IsKinematic) để nhận diện va chạm Trigger
        Rigidbody rb = pendingBuilding.GetComponent<Rigidbody>();
        if (rb == null) rb = pendingBuilding.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        Debug.Log($"Đang chọn {pendingBuilding.name}");
    }

    // Hàm xoay (Dùng cho cả phím R và UI Button)
    public void RotatePending()
    {
        if (pendingBuilding != null)
        {
            pendingBuilding.transform.Rotate(0, 90f, 0);
            Debug.Log("Đã xoay vật thể.");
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
        validator.ResetVisual(); // Trả lại màu thật cho nhà
        pendingBuilding.transform.SetParent(buildingParent);
        pendingBuilding.tag = "Building"; // Đánh dấu để các nhà sau không xây đè lên

        // Giải phóng biến để bắt đầu lượt xây mới
        pendingBuilding = null;
        validator = null;
        Debug.Log("Đã xây xong!");
    }

    private void CancelPlacement()
    {
        Destroy(pendingBuilding);
        pendingBuilding = null;
        validator = null;
    }

    // --- HÀM LƯU & TẢI DỮ LIỆU ---

    public void ExecuteSave()
    {
        SaveFileData data = new SaveFileData();
        foreach (Transform child in buildingParent)
        {
            if (child.CompareTag("Building"))
            {
                data.allBuildings.Add(new BuildingData
                {
                    prefabName = child.name.Replace("(Clone)", "").Trim(),
                    posX = child.position.x,
                    posY = child.position.y,
                    posZ = child.position.z,
                    rotY = child.eulerAngles.y // Lưu góc xoay quan trọng
                });
            }
        }
        SaveManager.Instance.Save(data);
    }

    public void ExecuteLoad()
    {
        SaveFileData data = SaveManager.Instance.Load();
        if (data == null) return;

        // Xóa sạch thành phố cũ
        foreach (Transform child in buildingParent) Destroy(child.gameObject);

        // Tái tạo thành phố từ JSON
        foreach (var bData in data.allBuildings)
        {
            GameObject prefab = buildingPrefabs.Find(p => p.name == bData.prefabName);
            if (prefab != null)
            {
                Vector3 pos = new Vector3(bData.posX, bData.posY, bData.posZ);
                Quaternion rot = Quaternion.Euler(0, bData.rotY, 0);
                GameObject newObj = Instantiate(prefab, pos, rot, buildingParent);
                newObj.tag = "Building";
            }
        }
        Debug.Log("Đã tải thành phố thành công.");
    }
}