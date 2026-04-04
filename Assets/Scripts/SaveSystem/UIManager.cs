using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Tham chiếu")]
    public BuildingManager buildingManager; // Kéo Object BuildingManager vào đây

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // --- CÁC HÀM GÁN VÀO BUTTON UI ---

    // Nút chọn công trình (truyền Index từ UI)
    public void OnClickSelectBuilding(int index)
    {
        buildingManager.StartPlacementPreview(index);
        Debug.Log("UI: Bắt đầu đặt công trình index " + index);
    }

    // Nút Save
    public void OnClickSave()
    {
        buildingManager.SaveGame();
    }

    // Nút Load
    public void OnClickLoad()
    {
        buildingManager.LoadGame();
    }
}