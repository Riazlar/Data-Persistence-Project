using System;
using System.IO;
using UnityEditor.Overlays;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string playerName;
    public int topScore;
    public string topPlayerName;

    [Serializable]
    class SavedData
    {
        public string savedPayerName;
        public int savedTopScore;
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTopScore();
    }

    public void SavePlayerName(string name)
    {
        playerName = name;
    }

    public void SaveTopScore()
    {
        SavedData data = new SavedData();
        data.savedTopScore = topScore;
        data.savedPayerName = playerName;
        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadTopScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SavedData data = JsonUtility.FromJson<SavedData>(json);

            topPlayerName = data.savedPayerName;
            topScore = data.savedTopScore;
        }
    }
}
