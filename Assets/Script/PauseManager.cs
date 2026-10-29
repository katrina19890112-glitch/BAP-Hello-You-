
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject menuPause;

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
}
