using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfileIcon : MonoBehaviour
{
    [Header("References (set in prefab)")]
    public Image backgroundImage;
    public TextMeshProUGUI initialsText;

    // Outlook-style color palette
    private static readonly Color[] profileColors = new Color[]
    {
        new Color(0.16f, 0.50f, 0.73f, 1f), // Steel Blue
        new Color(0.61f, 0.15f, 0.69f, 1f), // Purple
        new Color(0.85f, 0.26f, 0.21f, 1f), // Red
        new Color(0.00f, 0.59f, 0.53f, 1f), // Teal
        new Color(0.95f, 0.61f, 0.07f, 1f), // Amber
        new Color(0.30f, 0.69f, 0.31f, 1f), // Green
        new Color(0.40f, 0.23f, 0.72f, 1f), // Deep Purple
        new Color(0.80f, 0.36f, 0.36f, 1f), // Salmon
        new Color(0.13f, 0.59f, 0.95f, 1f), // Light Blue
        new Color(0.47f, 0.33f, 0.28f, 1f), // Brown
    };

    public void SetProfile(string senderName)
    {
        string initials = GetInitials(senderName);
        Color color = GetColorForName(senderName);

        if (initialsText != null)
        {
            initialsText.text = initials;
            initialsText.color = Color.white;
            initialsText.fontStyle = FontStyles.Bold;
        }

        if (backgroundImage != null)
        {
            backgroundImage.color = color;
        }
    }

    private string GetInitials(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "?";

        string[] words = name.Trim().Split(' ');

        if (words.Length >= 2)
        {
            return (words[0][0].ToString() + words[words.Length - 1][0].ToString()).ToUpper();
        }
        else
        {
            return words[0][0].ToString().ToUpper();
        }
    }

    private Color GetColorForName(string name)
    {
        int hash = 0;
        foreach (char c in name)
            hash = hash * 31 + c;

        return profileColors[Mathf.Abs(hash) % profileColors.Length];
    }
}