using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Sound Clips")]
    public AudioClip clickSafe;     
    public AudioClip clickReport;   
    public AudioClip errorGlitch;   
    public AudioClip uiHover;       
    public AudioClip uiClick;    

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        AudioListener.volume = 1.0f;
        AudioListener.volume = PlayerPrefs.GetFloat("GameVolume", 1.0f);
    }

    public void PlayHover() 
    {
        if (uiHover != null) sfxSource.PlayOneShot(uiHover);
    }

    public void PlayClick() 
    {
        if (uiClick != null) sfxSource.PlayOneShot(uiClick);
    }

    public void PlaySafe() => sfxSource.PlayOneShot(clickSafe);
    public void PlayReport() => sfxSource.PlayOneShot(clickReport);
    public void PlayError() => sfxSource.PlayOneShot(errorGlitch);
}