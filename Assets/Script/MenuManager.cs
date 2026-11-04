using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject menuCredits;
    public GameObject menuSettings;

    public void Settings()
    {
        menuSettings.SetActive(true);
    }

    public void BackSettings()
    {
        menuSettings.SetActive(false);
    }

    public void Credits()
    {
        menuCredits.SetActive(true);
    }

    public void BackCredits()
    {
        menuCredits.SetActive(false);
    }

    public void LevelSelector()
    {
        SceneManager.LoadScene("LevelSelector");
    }

    public void LevelSelectorNewGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("LevelSelector");
    }

    public void LevelSelectorMenu()
    {
        SceneManager.LoadScene("LevelSelector");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
