using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public AudioMixer audioMixer;

    void Awake()
    {
        
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);  

    }

    IEnumerator Start()
    {
        yield return null;   
        LoadSettings();
    }


    void LoadSettings()
    {
        int quality = PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel());
        QualitySettings.SetQualityLevel(quality);

        audioMixer.SetFloat("Master", PlayerPrefs.GetFloat("MasterVol", 0f));
        audioMixer.SetFloat("SFX", PlayerPrefs.GetFloat("SFXVol", 0f));
        audioMixer.SetFloat("Music", PlayerPrefs.GetFloat("MusicVol", 0f));
    }

    public void ToNextScene()
    {
        // Load the menu screen scene
        SceneManager.LoadScene("LevelSelector");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
