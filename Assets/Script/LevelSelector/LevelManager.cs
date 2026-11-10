using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelManager : MonoBehaviour
{
    static public LevelManager instance {get; private set;}

    [Header ("In Game Variable")]
    public bool DayFinish = false;
    public bool finishLevel = false;
    public Level currentLevel;
    public AudioClip winSFX;
    public int NumberHappy = 0;
    

    [Header ("In Level Selector variable")]
    public List<Level> levelsList;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReachStar()
    {
        DayFinish = true;
    }

    void Update()
    {
        if(DayFinish && !finishLevel)
        {
            SoundFXManager.instance.PlaySoundFx(winSFX, transform, 1f);
            finishLevel = true;
            Invoke("ActionRetardee", 3f);
        }
    }

    public void ClientHappy()
    {
        NumberHappy++;
        if(NumberHappy > 3)
        {
            NumberHappy = 3;
        }
    }

    void ActionRetardee()
    {
        currentLevel.isCompleted = true;
        PlayerData.SetBool("currentLevel.isCompleted", true);
        if(currentLevel != levelsList[levelsList.Count - 1])
        {
        levelsList[levelsList.IndexOf(currentLevel) + 1].isUnlocked = true;
        PlayerData.SetBool("levelsList[levelsList.IndexOf(currentLevel) + 1].isUnlocked", true);
        }
        if(NumberHappy == 3)
        {
            levelsList[levelsList.IndexOf(currentLevel)].isGold = true;
            PlayerData.SetBool("levelsList[levelsList.IndexOf(currentLevel)].isGold", true);
            levelsList[levelsList.IndexOf(currentLevel)].ClientHappy = 3;
            PlayerPrefs.SetInt("levelsList[levelsList.IndexOf(currentLevel)].ClientHappy", 3);
        }
        else if(NumberHappy == 2)
        {
            levelsList[levelsList.IndexOf(currentLevel)].ClientHappy = 2;
            PlayerPrefs.SetInt("levelsList[levelsList.IndexOf(currentLevel)].ClientHappy", 2);
        }
        else if(NumberHappy == 1)
        {
            levelsList[levelsList.IndexOf(currentLevel)].ClientHappy = 1;
            PlayerPrefs.SetInt("levelsList[levelsList.IndexOf(currentLevel)].ClientHappy", 1);
        }
        else if(NumberHappy == 0)
        {
            levelsList[levelsList.IndexOf(currentLevel)].ClientHappy = 0;
            PlayerPrefs.SetInt("levelsList[levelsList.IndexOf(currentLevel)].ClientHappy", 0);
        }
        DayFinish = false;
        finishLevel = false;
        StartCoroutine(changement());
        NumberHappy = 0;
    }



    IEnumerator changement()
    {
        SceneManager.LoadScene("ScenePostLevel");
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("LevelSelector");
    }
}
