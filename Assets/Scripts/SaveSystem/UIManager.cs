using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; // Singleton giúp Button dễ dàng gọi hàm
    public BuildingManager buildingManager;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    // Gán vào Button chọn công trình
    public void UI_SelectBuilding(int index) => buildingManager.StartPlacement(index);

    // Gán vào Button Save
    public void UI_SaveGame() => buildingManager.ExecuteSave();

    // Gán vào Button Load
    public void UI_LoadGame() => buildingManager.ExecuteLoad();
    // Gán vào Button Rotate

    public void UI_RotateBuilding()
    {
        if (buildingManager != null)
        {
            buildingManager.RotatePending();
            Debug.Log(" Đã nhấn nút Xoay.");
        }
    }
}