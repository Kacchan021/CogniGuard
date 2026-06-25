using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class LoadGameMenu : MonoBehaviour
{
    [Header("The 4 Data Cartridges")]
    public SaveFilePreset[] saveFiles = new SaveFilePreset[4];

    [Header("The 4 UI Slot Buttons")]
    public Button[] slotButtons = new Button[4]; 

    [Header("The SINGLE Info Panel")]
    public GameObject infoPanel;
    public TextMeshProUGUI infoNameText;
    public TextMeshProUGUI infoScoreText;
    public TextMeshProUGUI infoLevelText;
    public Button executeLoadButton;
    public Button executeDeleteButton;

    [Header("Scene Transition")]
    public string gameplaySceneName = "GameplayScene";

    public static SaveFilePreset ChosenSaveFile;
    private int currentlyHoveredSlot = -1;

    void Start()
    {
        if (infoPanel != null) infoPanel.SetActive(false);

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i; 
            Button btn = slotButtons[i];

            UpdateBasicButtonText(index);

            EventTrigger trigger = btn.gameObject.GetComponent<EventTrigger>();
            if (trigger == null) trigger = btn.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry enterEntry = new EventTrigger.Entry();
            enterEntry.eventID = EventTriggerType.PointerEnter;
            enterEntry.callback.AddListener((data) => { ShowSlotData(index); });
            trigger.triggers.Add(enterEntry);
        }

        if (executeLoadButton != null) executeLoadButton.onClick.AddListener(LoadSelectedGame);
        if (executeDeleteButton != null) executeDeleteButton.onClick.AddListener(DeleteSelectedGame);
    }

    private void UpdateBasicButtonText(int index)
    {
        TextMeshProUGUI btnText = slotButtons[index].GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null)
        {
            if (string.IsNullOrWhiteSpace(saveFiles[index].username) || saveFiles[index].username == "Empty Slot")
                btnText.text = "Empty Slot";
            else
                btnText.text = saveFiles[index].username;
        }
    }

    public void ShowSlotData(int index)
    {
        currentlyHoveredSlot = index;
        SaveFilePreset file = saveFiles[index];

        if (infoPanel != null) infoPanel.SetActive(true);

        if (file.username == "Empty Slot" || string.IsNullOrWhiteSpace(file.username))
        {
            infoNameText.text = "NO DATA FOUND";
            infoScoreText.text = "Score: --";
            infoLevelText.text = "Level: --";
            
            executeLoadButton.interactable = false;
            executeDeleteButton.interactable = false;
        }
        else
        {
            infoNameText.text = "AGENT: " + file.username;
            infoScoreText.text = "TOTAL HCRS: " + file.totalScore;
            infoLevelText.text = "DAY REACHED: " + file.currentLevel;
            
            executeLoadButton.interactable = true;
            executeDeleteButton.interactable = true;
        }
    }

    private bool isLoading = false;

    public void LoadSelectedGame()
    {
        if (isLoading) return;
        if (currentlyHoveredSlot == -1) return;

        isLoading = true;
        ChosenSaveFile = saveFiles[currentlyHoveredSlot];
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void DeleteSelectedGame()
    {
        if (currentlyHoveredSlot == -1) return;

        // FIXED: Now we call WipeSave() to permanently erase the PlayerPrefs from the hard drive!
        saveFiles[currentlyHoveredSlot].WipeSave();
        
        ShowSlotData(currentlyHoveredSlot);
        UpdateBasicButtonText(currentlyHoveredSlot);
    }
}