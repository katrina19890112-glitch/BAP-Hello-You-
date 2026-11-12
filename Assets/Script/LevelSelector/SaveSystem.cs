using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static readonly string path = Path.Combine(Application.persistentDataPath, "save.json");

    public static SaveData Load()
    {
        if (!File.Exists(path))
            return new SaveData();

        try
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erreur de chargement de la sauvegarde : " + e.Message);
            return new SaveData();
        }
    }

    public static void Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(path, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erreur de sauvegarde : " + e.Message);
        }
    }

    public static void Delete()
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}