using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Components")]
    public Slider volumeSlider;
    public Toggle fullscreenToggle;

    void Start()
    {
        AudioListener.pause = false;
        LoadSavedSettings();
    }

    private void LoadSavedSettings()
    {
        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1.0f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.value = savedVolume;                    
            volumeSlider.onValueChanged.AddListener(SetVolume);  
        }

        bool savedFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        Screen.fullScreen = savedFullscreen;

        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.RemoveAllListeners();
            fullscreenToggle.isOn = savedFullscreen;
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }
    }

    public void SetVolume(float newVolume)
    {
        AudioListener.volume = (newVolume <= 0.01f) ? 0.0f : newVolume;
        PlayerPrefs.SetFloat("GameVolume", newVolume);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
    }
}