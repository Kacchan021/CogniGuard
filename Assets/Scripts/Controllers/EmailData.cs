using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Email", menuName = "Email")]
public class EmailData : ScriptableObject
{
    [Header("Visible Email Content")]
    public string senderName;
    public string senderEmail;
    public string subject;
    public string time;
    public string previewText;
    [TextArea(5,15)]
    public string bodyText;

    [Header("Attachments & Links")]
    public bool hasAttachment;
    public string attachmentName;
    public bool hasLink;
    public string linkText;
    public string linkUrl;

    [Header("Game Logic & Scoring")]
    public bool isPhishing;
    public string threatCategory;    // "Safe", "Spear Phishing", "BEC", "Vendor Fraud", "Credential Harvesting", "Quid Pro Quo"
    public int scoreValue;

    [Header("End-Game Evaluation")]
    public string nistMapping;       // e.g., "NIST PR.AT-1: Awareness & Training"
    public List<string> phishingReasons;
    [TextArea(3,10)]
    public string feedbackText;

    [HideInInspector]
    public bool isDone;
}