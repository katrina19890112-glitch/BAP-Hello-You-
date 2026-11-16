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

    // quand le Slider change (On Value Changed), Unity appelle la m¨¦thode de settings.
    // playerprefs SetInt et SetFloat pour garder les valeurs dans PlayerPrefs.
    // .Save() pour enregistrer tout de suite, et ne pas perdre les changements si le jeu crash.

    public void ChangeQuality()
    {
        QualitySettings.SetQualityLevel(Dropdown.value);
        PlayerPrefs.SetInt("Quality", Dropdown.value);
        PlayerPrefs.Save();
    }

    public void ChangeMasterVol()
    {
        audioMixer.SetFloat("Master", masterVol.value);
        PlayerPrefs.SetFloat("MasterVol", masterVol.value);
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
