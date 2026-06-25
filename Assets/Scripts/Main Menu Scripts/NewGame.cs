using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewGame : MonoBehaviour
{
    [Header("1. Type Username")]
    [SerializeField] private GameObject newGameInputPanel;
    [SerializeField] private TMP_InputField usernameInputField;
    [SerializeField] private GameObject warningText; 

    [Header("2. Slot Selection UI")]
    [SerializeField] private GameObject slotSelectionPanel; 
    public SaveFilePreset[] allSaveSlots = new SaveFilePreset[4]; 
    public Button[] slotButtons = new Button[4]; // <-- THESE MUST BE ASSIGNED IN THE INSPECTOR!

    [Header("3. Overwrite Popup")]
    [SerializeField] private GameObject overwritePopup;
    private SaveFilePreset pendingSlotToOverwrite;

    [Header("Scene Management")]
    [SerializeField] private string nextSceneName; 

    private string pendingPlayerName;
    private bool isLoading = false;

    private void Start()
    {
        UpdateAllButtonTexts();
    }

    private void UpdateAllButtonTexts()
    {
        // Safety check to make sure you assigned the buttons in the inspector!
        if (slotButtons == null || slotButtons.Length == 0 || slotButtons[0] == null)
        {
            Debug.LogWarning("NEW GAME SCRIPT: Slot Buttons are not assigned in the Inspector!");
            return;
        }

        for (int i = 0; i < slotButtons.Length; i++)
        {
            if (slotButtons[i] != null && allSaveSlots[i] != null)
            {
                // Added (true) so it can find the text even if the panel is currently hidden!
                TextMeshProUGUI btnText = slotButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
                
                if (btnText != null)
                {
                    if (string.IsNullOrWhiteSpace(allSaveSlots[i].username) || allSaveSlots[i].username == "Empty Slot")
                        btnText.text = "Empty Slot";
                    else
                        btnText.text = allSaveSlots[i].username;
                }
            }
        }
    }

    public void StartNewGame()
    {
        if (isLoading) return;
        
        pendingPlayerName = usernameInputField.text;

        if (string.IsNullOrWhiteSpace(pendingPlayerName))
        {
            if (warningText != null) warningText.SetActive(true);
            return;
        }

        if (warningText != null) warningText.SetActive(false);

        if (newGameInputPanel != null) newGameInputPanel.SetActive(false);
        if (slotSelectionPanel != null) slotSelectionPanel.SetActive(true);
        
        UpdateAllButtonTexts();
    }

    public void GoBackToInputScreen()
    {
        if (slotSelectionPanel != null) slotSelectionPanel.SetActive(false);
        if (newGameInputPanel != null) newGameInputPanel.SetActive(true);
    }

    public void OnSlotButtonClicked(int slotIndex)
    {
        SaveFilePreset chosenSlot = allSaveSlots[slotIndex];

        if (chosenSlot.username != "Empty Slot" && !string.IsNullOrWhiteSpace(chosenSlot.username))
        {
            pendingSlotToOverwrite = chosenSlot;
            if (slotSelectionPanel != null) slotSelectionPanel.SetActive(false); 
            overwritePopup.SetActive(true);
            return;
        }

        FinalizeAndStartGame(chosenSlot);
    }

    public void ConfirmOverwrite()
    {
        if (pendingSlotToOverwrite != null)
        {
            FinalizeAndStartGame(pendingSlotToOverwrite);
        }
    }

    public void CancelOverwrite()
    {
        overwritePopup.SetActive(false);
        pendingSlotToOverwrite = null;
        if (slotSelectionPanel != null) slotSelectionPanel.SetActive(true); 
    }

    private void FinalizeAndStartGame(SaveFilePreset slot)
    {
        isLoading = true;

        slot.WipeSave(); 
        slot.ResetToDefault(pendingPlayerName);
        slot.SaveToDisk(); 
        
        LoadGameMenu.ChosenSaveFile = slot;
        SceneManager.LoadScene(nextSceneName);
    }
}