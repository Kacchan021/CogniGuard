using UnityEngine;
using UnityEngine.UI;

public class DirectoryManager : MonoBehaviour
{
    [Header("Directory UI Panel")]
    public GameObject directoryPanel;

    [Header("Tabs (Optional)")]
    public GameObject orgChartTab;
    public GameObject softwareTab;
    public GameObject vendorsTab;

    [Header("Tab Buttons (Optional)")]
    public Button orgChartButton;
    public Button softwareButton;
    public Button vendorsButton;

    private void Start()
    {
        if (directoryPanel != null)
        {
            directoryPanel.SetActive(false);
        }

        // Setup button listeners if they exist
        if (orgChartButton != null) orgChartButton.onClick.AddListener(ShowOrgChart);
        if (softwareButton != null) softwareButton.onClick.AddListener(ShowSoftware);
        if (vendorsButton != null) vendorsButton.onClick.AddListener(ShowVendors);
    }

    public void ToggleDirectory()
    {
        if (directoryPanel != null)
        {
            bool isActive = directoryPanel.activeSelf;
            directoryPanel.SetActive(!isActive);
            
            // Default to Org Chart when opening
            if (!isActive)
            {
                ShowOrgChart();
            }
        }
    }

    public void CloseDirectory()
    {
        if (directoryPanel != null)
        {
            directoryPanel.SetActive(false);
        }
    }

    public void ShowOrgChart()
    {
        SetTabsActive(true, false, false);
    }

    public void ShowSoftware()
    {
        SetTabsActive(false, true, false);
    }

    public void ShowVendors()
    {
        SetTabsActive(false, false, true);
    }

    private void SetTabsActive(bool org, bool software, bool vendors)
    {
        if (orgChartTab != null) orgChartTab.SetActive(org);
        if (softwareTab != null) softwareTab.SetActive(software);
        if (vendorsTab != null) vendorsTab.SetActive(vendors);
    }
}
