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

    const float MinLinear = 0.0001f;
    const string KeyMaster = "MasterVol01";
    const string KeySFX = "SFXVol01";
    const string KeyMusic = "MusicVol01";

    bool loading;

    void Start()
    {
        loading = true;

        foreach (var s in new[] { masterVol, sfxVol, musicVol })
        {
            s.minValue = MinLinear;
            s.maxValue = 1f;
            s.wholeNumbers = false;
        }
        LoadSetting();
        loading = false;
    }
    static float ToDecibel(float linear)
    {
        return Mathf.Log10(Mathf.Clamp(linear, MinLinear, 1f)) * 20f;
    }

    void ApplyVolume(string param, float linear)
    {
        audioMixer.SetFloat(param, ToDecibel(linear));
    }

    void LoadSetting()
    {
        int quality = PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel());

        // Limite la valeur chargée du Master à 0 dB maximum
        float master = PlayerPrefs.GetFloat(KeyMaster, 0.5f);
        float sfx = PlayerPrefs.GetFloat(KeySFX, 0.8f);
        float music = PlayerPrefs.GetFloat(KeyMusic, 0.8f);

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
        if (loading) return;
        ApplyVolume("Master", masterVol.value);
        PlayerPrefs.SetFloat(KeyMaster, masterVol.value);
        PlayerPrefs.Save();
    }

    public void ChangeSFXVol()
    {
        if (loading) return;
        ApplyVolume("SFX", sfxVol.value);
        PlayerPrefs.SetFloat(KeySFX, sfxVol.value);
        PlayerPrefs.Save();
    }

    public void ChangeMusicVol()
    {
        if (loading) return;
        ApplyVolume("Music", musicVol.value);
        PlayerPrefs.SetFloat(KeyMusic, musicVol.value);
        PlayerPrefs.Save();
    }

}
