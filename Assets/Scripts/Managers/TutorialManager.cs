using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial Panel")]
    public GameObject tutorialPanel;
    public TextMeshProUGUI tutorialTitleText;
    [TextArea(10,20)]
    public string tutorialBodyContent;
    public TextMeshProUGUI tutorialBodyText;

    void Start()
    {
        // Only show on Level 0
        if (GameManager.Instance != null &&
            GameManager.Instance.activeSave != null &&
            GameManager.Instance.activeSave.currentLevel == 0)
        {
            ShowTutorial();
        }
        else
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
        }
    }

    private void ShowTutorial()
    {
        Time.timeScale = 0f;

        if (tutorialPanel != null) tutorialPanel.SetActive(true);
        if (tutorialTitleText != null) tutorialTitleText.text = "WELCOME TO APEX LOGISTICS";
        if (tutorialBodyText != null) tutorialBodyText.text = tutorialBodyContent;
    }

    public void CloseTutorial()
    {
        Time.timeScale = 1f; 
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
    }
}