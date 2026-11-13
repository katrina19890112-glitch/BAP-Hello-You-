using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public GameObject menuCredits;
    public GameObject menuSettings;
    public GameObject menuSecurity;
    public GameObject menuexit;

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
        SaveSystem.Delete();
        menuSecurity.SetActive(false);
        StartCoroutine(ExitSave());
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

    IEnumerator ExitSave()
    {
        menuexit.SetActive(true);
        yield return new WaitForSeconds(3f);
        Application.Quit();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
