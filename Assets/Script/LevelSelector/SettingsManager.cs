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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ChangeQuality()
    {
        QualitySettings.SetQualityLevel(Dropdown.value);
    }

    public void ChangeMasterVol()
    {
        audioMixer.SetFloat("Master", masterVol.value);
    }
    public void ChangeSFXVol()
    {
        audioMixer.SetFloat("SFX", sfxVol.value);
    }
    public void ChangeMusicVol()
    {
        audioMixer.SetFloat("Music", musicVol.value);
    }
}
