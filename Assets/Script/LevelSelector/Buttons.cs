using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{

    public void OnPlay()
    {
        SceneManager.LoadScene("LevelSelector");
    }

    public void OnSelectLevel(int levelNum)
    {
        if (levelNum > 0)
        {
            LevelManager.instance.currentLevel = LevelManager.instance.levelsList[levelNum - 1];
            SceneManager.LoadScene("Day" + levelNum.ToString());
        }
    }

    public void OnHome()
    {
        SceneManager.LoadScene("Menu");
    }

    public void OnExit()
    {
        Application.Quit();
    }
}
