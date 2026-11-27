using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class SaveLoadData : MonoBehaviour
{
    private static string saveFilePath;
    public static SaveLoadData singleton;
    public Data data;

    private void Awake()
    {
        if(singleton == null)
        {
            saveFilePath = Path.Combine(Application.persistentDataPath, "save.json");
            singleton = this;
            data = new Data();
            Load();
        }
    }

    public static void Save()
    {
        File.WriteAllText(saveFilePath, singleton.JSON); 
        RefreshExposedData();
    }

    public static void Load()
    {
        singleton.data = JsonUtility.FromJson<Data>(LoadJSON());
        RefreshExposedData();
    }

    private static void RefreshExposedData()
    {
        ExposedProperty.GetOrCreate<int>("meta_coins", "main_menu").Set(singleton.data.metaCoins);
    }

    private static string LoadJSON()
    {
        if (!File.Exists(saveFilePath))
        {
            Debug.LogWarning($"File not found, create new: {saveFilePath}");
            Save();
        }
        return File.ReadAllText(saveFilePath);
    }

    private string JSON
    {
        get { return JsonUtility.ToJson(data, true); }
    }

    [Serializable]
    public class Data
    {
        public int metaCoins;

    }
}
