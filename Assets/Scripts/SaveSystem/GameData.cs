using System.Collections.Generic;

[System.Serializable]
public class BuildingData
{
    public string prefabName;
    public float posX, posY, posZ;
    public float rotY; // Lưu góc xoay để khi load nhà không bị quay sai hướng
}

[System.Serializable]
public class SaveFileData
{
    // Danh sách chứa tất cả công trình trong thành phố
    public List<BuildingData> allBuildings = new List<BuildingData>();
}