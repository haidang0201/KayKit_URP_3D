using System.Collections.Generic;

[System.Serializable]
public class BuildingData
{
    public string prefabName;
    public float posX, posY, posZ;
}

[System.Serializable]
public class SaveFileData
{
    public List<BuildingData> allBuildings = new List<BuildingData>();
}