using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject menuCredits;
    public GameObject menuSettings;
    public GameObject menuSecurity;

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

    public void ResetPlayerData()
    {
        PlayerPrefs.DeleteAll();
        menuSecurity.SetActive(false);
    }

    public void Security()
    {
        menuSecurity.SetActive(true);
    }

    public void SecurityNo()
    {
        menuSecurity.SetActive(false);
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
