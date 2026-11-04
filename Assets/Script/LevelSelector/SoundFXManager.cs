using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager instance;

    [SerializeField] AudioSource SoundFXObject;


    void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            Destroy(SoundFXObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySoundFx(AudioClip audioClip, Transform transformSpawn, float volume)
    {
        AudioSource audioSource = Instantiate(SoundFXObject, transformSpawn.position, Quaternion.identity);

        audioSource.clip = audioClip;

        audioSource.volume = volume;

        audioSource.Play();

        float length = audioClip.length;

        Destroy(audioSource.gameObject, length);
    }


}
