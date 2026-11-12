using System;
using System.Collections.Generic;

[Serializable]
public class LevelSaveData
{
    public int levelID;
    public bool isUnlocked;
    public bool isCompleted;
    public bool isGold;
    public int clientHappy;
}

[Serializable]
public class SaveData
{
    public List<LevelSaveData> levels = new List<LevelSaveData>();

    public LevelSaveData GetLevel(int id)
    {
        return levels.Find(l => l.levelID == id);
    }

    public LevelSaveData GetOrCreateLevel(int id)
    {
        LevelSaveData data = GetLevel(id);
        if (data == null)
        {
            data = new LevelSaveData { levelID = id };
            levels.Add(data);
        }
        return data;
    }
}