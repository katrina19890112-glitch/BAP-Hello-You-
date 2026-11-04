using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject menuPause;
    public GameObject menuSettings;

    [Header("Animations")]
    public Animator[] animators; 

    private void Start()
    {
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
        menuPause.SetActive(false);
        Time.timeScale = 1f;
    }


    public void ClosePauseMenu()
    {
        menuPause.SetActive(false);
        menuSettings.SetActive(false);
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

    public void BackToHome()
    {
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
}
