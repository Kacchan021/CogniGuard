using UnityEngine;
using System.Collections.Generic; 

[System.Serializable] 
public class LevelDataRecord
{
    public int levelNumber;
    public float hcrsScore;
    public float accuracyA;
    public int correctCount;
    public int lapses;
    public float responseTime;
}

[CreateAssetMenu(fileName = "NewSaveFile", menuName = "CogniGuard/Save File")]
public class SaveFilePreset : ScriptableObject
{
    [Header("Player Information")]
    public string username = "Empty Slot";
    public int currentLevel = 0;
    public int totalScore = 0;

    [Header("Level Progress")]
    public List<LevelDataRecord> levelRecords = new List<LevelDataRecord>();

    private void OnEnable()
    {
        if (PlayerPrefs.HasKey(this.name))
        {
            JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(this.name), this);
        }
    }

    public void SaveToDisk()
    {
        string jsonData = JsonUtility.ToJson(this);
        PlayerPrefs.SetString(this.name, jsonData);
        PlayerPrefs.Save();
        Debug.Log("Game saved permanently for: " + this.name);
    }

    public void WipeSave()
    {
        username = "Empty Slot";
        currentLevel = 0;
        totalScore = 0;
        levelRecords.Clear();
        PlayerPrefs.DeleteKey(this.name);
        PlayerPrefs.Save();
    }
    
    [ContextMenu("Force Delete PlayerPrefs")]
    public void ForceDelete()
    {
        PlayerPrefs.DeleteKey(this.name);
        PlayerPrefs.Save();
        Debug.Log("Ghost data deleted! You can now dictate the level.");
    }

    public void ResetToDefault(string newName)
    {
        username = newName;
        currentLevel = 0;
        totalScore = 0;
        levelRecords.Clear();
    }

    public void SaveLevelScore(int level, float hcrs, float accuracyA, int correct, int lapses, float time)
    {
        LevelDataRecord existingRecord = levelRecords.Find(r => r.levelNumber == level);
        if (existingRecord != null)
        {
            existingRecord.hcrsScore = hcrs;
            existingRecord.accuracyA = accuracyA;
            existingRecord.correctCount = correct;
            existingRecord.lapses = lapses;
            existingRecord.responseTime = time;
        }
        else
        {
            levelRecords.Add(new LevelDataRecord
            {
                levelNumber = level,
                hcrsScore = hcrs,
                accuracyA = accuracyA,
                correctCount = correct,
                lapses = lapses,
                responseTime = time
            });
        }
    }
}