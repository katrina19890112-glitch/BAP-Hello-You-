using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class levelManager : MonoBehaviour
{
    static public levelManager instance;

    [Header ("In Game Variable")]
    public bool DayFinish = false;
    public bool finishLevel = false;
    public Level currentLevel;
    public AudioClip winSFX;
    public int NumberHappy = 0;
    

    [Header ("In Level Selector variable")]
    public List<Level> levelsList;

    public void Awake()
    {
        if (instance != null) 
        {
            Destroy(gameObject);
            
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ReachStar(GameObject player)
    {
        DayFinish = true;
    }

    void Update()
    {
        if(DayFinish && !finishLevel)
        {
            //SoundFXManager.instance.PlaySoundFx(winSFX, transform, 1f);
            finishLevel = true;
            Invoke("ActionRetardee", 3f);
        }
    }

    public void ClientHappy()
    {
        NumberHappy++;
        if(NumberHappy > 3)
        {
            NumberHappy--;
        }
    }

    void ActionRetardee()
    {
        currentLevel.isCompleted = true;
        if(currentLevel != levelsList[levelsList.Count - 1])
        {
        levelsList[levelsList.IndexOf(currentLevel) + 1].isUnlocked = true;
        }
        if(NumberHappy == 3)
        {
            levelsList[levelsList.IndexOf(currentLevel)].isGold = true;
        }
        NumberHappy = 0;
        DayFinish = false;
        finishLevel = false;
        SceneManager.LoadScene("LevelSelector");
    }
}
