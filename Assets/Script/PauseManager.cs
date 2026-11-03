using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject menuPause;
    public GameObject menuSettings;

    public void Pause()
    {
        menuPause.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reprendre()
    {
        menuPause.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Settings()
    {
        menuSettings.SetActive(true);
    }

    public void BackSettings()
    {
        menuSettings.SetActive(false);
    }

    public void LevelSelector()
    {
        SceneManager.LoadScene("LevelSelector");
    }
}
