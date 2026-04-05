using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    private string savePath;

    void Awake()
    {
        Instance = this;
        savePath = Path.Combine(Application.persistentDataPath, "city_data.json");
    }

    public void Save(SaveFileData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Đã lưu dữ liệu xuống JSON.");
    }

    public SaveFileData Load()
    {
        if (!File.Exists(savePath)) return null;
        string json = File.ReadAllText(savePath);
        return JsonUtility.FromJson<SaveFileData>(json);
    }
}