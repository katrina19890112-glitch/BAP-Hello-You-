using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class LevelManager : MonoBehaviour
{
    static public LevelManager instance { get; private set; }

    [Header("In Game Variable")]
    public bool DayFinish = false;
    public bool finishLevel = false;
    public bool PostLevel = false;
    public Level currentLevel;
    public AudioClip winSFX;
    public int NumberHappy = 0;

    [Header("In Level Selector variable")]
    public List<Level> levelsList;

    private SaveData saveData;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadProgress();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void LoadProgress()
    {
        saveData = SaveSystem.Load();

        foreach (Level level in levelsList)
        {
            LevelSaveData data = saveData.GetLevel(level.levelID);
            if (data != null)
            {
                level.isUnlocked = data.isUnlocked;
                level.isCompleted = data.isCompleted;
                level.isGold = data.isGold;
                level.ClientHappy = data.clientHappy;
            }
        }
    }

    public int GetClientHappyByID(int targetID)
    {
        foreach (Level level in levelsList)
        {
            if (level.levelID == targetID)
            {
                return level.ClientHappy;
            }
        }

    Debug.LogWarning("Aucun niveau trouvé avec l'ID : " + targetID);
    return 0;
}

    void SaveLevel(Level level)
    {
        LevelSaveData data = saveData.GetOrCreateLevel(level.levelID);
        data.isUnlocked = level.isUnlocked;
        data.isCompleted = level.isCompleted;
        data.isGold = level.isGold;
        data.clientHappy = level.ClientHappy;
    }

    public void ReachStar()
    {
        DayFinish = true;
    }

    void Update()
    {
        if (DayFinish && !finishLevel /*&& !PostLevel*/)
        {
            SoundFXManager.instance.PlaySoundFx(winSFX, transform, 1f);
            finishLevel = true;
            Invoke("ActionRetardee", 1f);
        }
        /*else if(DayFinish && !finishLevel && PostLevel)
        {
            finishLevel = false;
            DayFinish = false;
            PostLevel = false;
            SceneFader.Load("LevelSelector");
        }*/
    }

    public void ClientHappy()
    {
        NumberHappy++;
        if (NumberHappy > 3)
        {
            NumberHappy = 3;
        }
    }

    void ActionRetardee()
    {
        currentLevel.isCompleted = true;
        if (currentLevel.ClientHappy < NumberHappy)
        {
            currentLevel.ClientHappy = NumberHappy;
        }
        if (currentLevel.ClientHappy == 3)
        {
            currentLevel.isGold = true;
        }
        else
        {
            currentLevel.isGold = false;
        }
        SaveLevel(currentLevel);

        int index = levelsList.IndexOf(currentLevel);
        if (index < levelsList.Count - 1)
        {
            Level next = levelsList[index + 1];
            next.isUnlocked = true;
            SaveLevel(next);
        }

        SaveSystem.Save(saveData);

        //DayFinish = false;
        //finishLevel = false;

        NumberHappy = 0;
        changement();
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CancelInvoke();

        DayFinish = false;
        finishLevel = false;
    }

    private void changement()
    {
        string sceneName = "LevelSelector";
        string TextAffichage = "Quelques heures plus tard !";
        if(!PostLevel)
        {
        sceneName = string.IsNullOrEmpty(currentLevel.postLevelSceneName)
            ? "ScenePostLevel"
            : currentLevel.postLevelSceneName;
        PostLevel = true;
        TextAffichage = "Quelques heures plus tard !";
        }
        else if(PostLevel)
        {
            sceneName = "LevelSelector";
            DayFinish = false;
            finishLevel = false;
            PostLevel = false;
            TextAffichage = "La nuit passe !";
        }
        SceneFader.Load(sceneName, TextAffichage, 1 , 2);
    }
}