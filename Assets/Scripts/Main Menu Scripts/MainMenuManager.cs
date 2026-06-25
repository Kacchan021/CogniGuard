using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenuManager : MonoBehaviour
{
    [Header ("Panel References")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject quitPanel;

    [Header("Disclaimer Panel")]
    [SerializeField] private GameObject disclaimerPanel;

    [Header("Button References")]
    [SerializeField] private GameObject newGameButton;
    [SerializeField] private GameObject loadGameButton;
    [SerializeField] private List<GameObject> mainMenuButtons; 
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private GameObject creditsButton;
    [SerializeField] private GameObject quitButton;

    [Header("Animator References")]
    [SerializeField] private GameObject mainPanelObject;
    [SerializeField] private Animator mainPanelAnimator;
    [SerializeField] private bool invertMainPanelAnimator = false; 
    
    [SerializeField] private GameObject loadPanelObject;
    [SerializeField] private Animator loadPanelAnimator;
    [SerializeField] private bool invertLoadPanelAnimator = false;
    
    [SerializeField] private GameObject settingsObject;
    [SerializeField] private Animator settingsAnimator;
    [SerializeField] private bool invertSettingsAnimator = false;

    [SerializeField] private GameObject newGamePanelObject;
    [SerializeField] private Animator newGamePanelAnimator;
    [SerializeField] private bool invertNewGamePanelAnimator = false;

    // State Trackers
    private bool isMainMenuOpen = false;
    private bool isLoadPanelOpen = false;
    private bool isSettingsOpen = false;
    private bool isNewGamePanelOpen = false; 

    void Start()
    {
        // 0 = hasn't seen it, 1 = has seen it
        if (PlayerPrefs.GetInt("HasSeenDisclaimer", 0) == 0)
        {
            if (disclaimerPanel != null) disclaimerPanel.SetActive(true);
            HideMainMenu();
        }
        else
        {
            if (disclaimerPanel != null) disclaimerPanel.SetActive(false);
            ShowMainMenu();
        }
    }

    public void AcceptDisclaimer()
    {
        PlayerPrefs.SetInt("HasSeenDisclaimer", 1);
        PlayerPrefs.Save();

        if (disclaimerPanel != null) disclaimerPanel.SetActive(false);
        ShowMainMenu();
    }

    // ==========================================
    // CORE MENU NAVIGATION
    // ==========================================

    public void OpenMainMenuPanel()
    {
        SetPanelStates(true, false, false, false);
        SetMainMenuButtonsActive(false);
        SetSideButtonsActive(true, true, true);
    }

    public void OpenSettingsPanel()
    {
        SetPanelStates(false, true, false, false);
        SetMainMenuButtonsActive(true);
        settingsButton.SetActive(false);
    }

    public void OpenCreditsPanel()
    {
        SetPanelStates(false, false, true, false);
        SetMainMenuButtonsActive(true);
        creditsButton.SetActive(false);
    }

    private void SetPanelStates(bool main, bool settings, bool credits, bool quit)
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(main);
        if (settingsPanel) settingsPanel.SetActive(settings);
        if (creditsPanel) creditsPanel.SetActive(credits);
        if (quitPanel) quitPanel.SetActive(quit);
    }

    private void SetMainMenuButtonsActive(bool active)
    {
        foreach (var button in mainMenuButtons)
        {
            if(button) button.SetActive(active);
        }
    }

    private void SetSideButtonsActive(bool settings, bool credits, bool quit)
    {
        if(settingsButton) settingsButton.SetActive(settings);
        if(creditsButton) creditsButton.SetActive(credits);
        if(quitButton) quitButton.SetActive(quit);
    }

    // ==========================================
    // ANIMATION CONTROL
    // ==========================================

    public void ShowMainMenu()
    {
        isMainMenuOpen = true;
        if (mainPanelObject != null) mainPanelObject.SetActive(true);
        
        if (mainPanelAnimator != null)
        {
            bool animValue = invertMainPanelAnimator ? !isMainMenuOpen : isMainMenuOpen;
            mainPanelAnimator.SetBool("IsOpen", animValue);
        }
        else if (mainPanelObject != null)
        {
            mainPanelObject.SetActive(true);
        }
    }

    public void HideMainMenu()
    {
        isMainMenuOpen = false;
        
        if (mainPanelAnimator != null)
        {
            bool animValue = invertMainPanelAnimator ? !isMainMenuOpen : isMainMenuOpen;
            mainPanelAnimator.SetBool("IsOpen", animValue);
        }
        else if (mainPanelObject != null)
        {
            mainPanelObject.SetActive(false);
        }
    }

    public void ToggleMainMenu()
    {
        if (isMainMenuOpen) HideMainMenu();
        else ShowMainMenu();
    }

    public void ToggleMainMenuOut()
    {
        HideMainMenu(); 
    }

    // ==========================================
    // NEW GAME PANEL TOGGLE
    // ==========================================
    public void ToggleNewGame()
    {
        isNewGamePanelOpen = !isNewGamePanelOpen;

        if (isNewGamePanelOpen)
        {
            HideMainMenu();

            if (newGamePanelObject != null) newGamePanelObject.SetActive(true);

            if (newGamePanelAnimator != null)
            {
                bool animValue = invertNewGamePanelAnimator ? !isNewGamePanelOpen : isNewGamePanelOpen;
                newGamePanelAnimator.SetBool("IsOpen", animValue);
            }
            else if (newGamePanelObject != null)
            {
                newGamePanelObject.SetActive(true);
            }
        }
        else
        {
            if (newGamePanelAnimator != null)
            {
                newGamePanelAnimator.SetBool("IsOpen", invertNewGamePanelAnimator ? true : false);
            }
            else if (newGamePanelObject != null)
            {
                newGamePanelObject.SetActive(false);
            }

            ShowMainMenu();
        }
    }

    public void ToggleLoadSave()
    {
        isLoadPanelOpen = !isLoadPanelOpen;

        if (isLoadPanelOpen)
        {
            HideMainMenu();

            if (loadPanelObject != null) loadPanelObject.SetActive(true);

            if (loadPanelAnimator != null)
            {
                bool animValue = invertLoadPanelAnimator ? !isLoadPanelOpen : isLoadPanelOpen;
                loadPanelAnimator.SetBool("IsOpen", animValue);
            }
            else if (loadPanelObject != null)
            {
                loadPanelObject.SetActive(true);
            }
        }
        else
        {
            if (loadPanelAnimator != null)
            {
                loadPanelAnimator.SetBool("IsOpen", invertLoadPanelAnimator ? true : false);
            }
            else if (loadPanelObject != null)
            {
                loadPanelObject.SetActive(false);
            }

            ShowMainMenu();
        }
    }

    public void ToggleSettings()
    {
        isSettingsOpen = !isSettingsOpen;

        if (isSettingsOpen)
        {
            HideMainMenu();

            if (settingsObject != null) settingsObject.SetActive(true);

            if (settingsAnimator != null)
            {
                bool animValue = invertSettingsAnimator ? !isSettingsOpen : isSettingsOpen;
                settingsAnimator.SetBool("IsOpen", animValue);
            }
            else if (settingsObject != null)
            {
                settingsObject.SetActive(true);
            }
        }
        else
        {
            if (settingsAnimator != null)
            {
                settingsAnimator.SetBool("IsOpen", invertSettingsAnimator ? true : false);
            }
            else if (settingsObject != null)
            {
                settingsObject.SetActive(false);
            }

            ShowMainMenu();
        }
    }

    public void ReturnToMainMenu()
    {
        if (isSettingsOpen) ToggleSettings();
        if (isLoadPanelOpen) ToggleLoadSave();
        if (isNewGamePanelOpen) ToggleNewGame(); 

        ShowMainMenu();
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}