using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject menuPause;
    public GameObject menuSettings;
    public GameObject creditScene;
    public GameObject confirmQuitPanel;

    [Header("Animations")]
    public Animator[] animators; 

    private void Start()
    {
        if (confirmQuitPanel != null) confirmQuitPanel.SetActive(false);
        foreach (Animator anim in animators)
        {
            if (anim != null)
            {
                anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
        }
    }

    public void Pause()
    {
        menuPause.SetActive(true);
        Time.timeScale = 0f;
        SetAnimations();
    }

    public void Reprendre()
    {
        Time.timeScale = 1f;
        menuPause.SetActive(false);
    }

    public void Credit()
    {
        creditScene.SetActive(true);
    }

    public void BackToPause()
    {
        creditScene.SetActive(false);
    }

    public void ClosePauseMenu()
    {
        Time.timeScale = 1f;
        menuPause.SetActive(false);
        menuSettings.SetActive(false);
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
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelector");
    }

    public void BackToHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void SaveDate()
    {
        
    }

    public void SetAnimations()
    {
        foreach (Animator anim in animators)
        {
            if (anim != null)
            {
                anim.SetTrigger("PausCond");
            }
        }
    }

    public void OpenConfirmQuit()
    {
        confirmQuitPanel.SetActive(true);
    }

    public void CancelConfirmQuit()
    {
        confirmQuitPanel.SetActive(false);
    }

    public void ConfirmQuit()
    {
        confirmQuitPanel.SetActive(false);
        LevelSelector();
    }

    public void QuitGame()   
    {
        StartCoroutine(QuitRoutine());
    }

    private IEnumerator QuitRoutine()
    {
        PlayerPrefs.Save();
        yield return new WaitForSeconds(0.5f);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
