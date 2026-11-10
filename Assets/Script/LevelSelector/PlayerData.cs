using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static int ConditionBoss = 0;
    public static void SetBool(string key, bool value) 
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
    }

    public static bool GetBool(string key, bool defaultValue = false) 
    {
        if (!PlayerPrefs.HasKey(key))
            return defaultValue;

        return PlayerPrefs.GetInt(key) == 1;
    }

    public static void SetBossRush(string key, int total) 
    {
        PlayerPrefs.SetInt(key, total);
    }

    public static int GetBossRush(string key) 
    {
        return PlayerPrefs.GetInt(key);
    }
}
