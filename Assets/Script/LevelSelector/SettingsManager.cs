using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    public TMP_Dropdown Dropdown;
    public AudioMixer audioMixer;
    public Slider masterVol, sfxVol, musicVol;

    void Start()
    {
        // Sécurise la limite maximale du Slider dans l'interface
        masterVol.maxValue = -20f;
        LoadSetting();
    }

    void LoadSetting()
    {
        int quality = PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel());
        
        // Limite la valeur chargée du Master à 0 dB maximum
        float master = Mathf.Min(PlayerPrefs.GetFloat("MasterVol", 0f), -20f);
        float sfx = PlayerPrefs.GetFloat("SFXVol", 0f);
        float music = PlayerPrefs.GetFloat("MusicVol", 0f);

        Dropdown.SetValueWithoutNotify(quality);
        masterVol.SetValueWithoutNotify(master);
        sfxVol.SetValueWithoutNotify(sfx);
        musicVol.SetValueWithoutNotify(music);

        QualitySettings.SetQualityLevel(quality);
        audioMixer.SetFloat("Master", master);
        audioMixer.SetFloat("SFX", sfx);
        audioMixer.SetFloat("Music", music);
    }

    public void ChangeQuality()
    {
        QualitySettings.SetQualityLevel(Dropdown.value);
        PlayerPrefs.SetInt("Quality", Dropdown.value);
        PlayerPrefs.Save();
    }

    public void ChangeMasterVol()
    {
        float clampedMaster = Mathf.Min(masterVol.value, -20f);
        masterVol.SetValueWithoutNotify(clampedMaster);

        audioMixer.SetFloat("Master", clampedMaster);
        PlayerPrefs.SetFloat("MasterVol", clampedMaster);
        PlayerPrefs.Save();
    }

    public void ChangeSFXVol()
    {
        audioMixer.SetFloat("SFX", sfxVol.value);
        PlayerPrefs.SetFloat("SFXVol", sfxVol.value);
        PlayerPrefs.Save();
    }

    public void ChangeMusicVol()
    {
        audioMixer.SetFloat("Music", musicVol.value);
        PlayerPrefs.SetFloat("MusicVol", musicVol.value);
        PlayerPrefs.Save();
    }
}
