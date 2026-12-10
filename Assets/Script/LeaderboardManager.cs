using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string nama;
    public float highscore;

    public LeaderboardEntry(string nama, float highscore)
    {
        this.nama = nama;
        this.highscore = highscore;
    }
}

[Serializable]
public class LeaderboardRow
{
    public TextMeshProUGUI posisi;
    public TextMeshProUGUI nama;
    public TextMeshProUGUI highscore;
}

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    [Header("Baris Leaderboard (urut dari peringkat 1)")]
    [SerializeField] private LeaderboardRow[] rows;

    [Header("Pemain")]
    [SerializeField] private string defaultPlayerName = "Player";
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private int maxEntries = 10;

    private string leaderboardFilePath;
    private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        leaderboardFilePath = Path.Combine(Application.persistentDataPath, "leaderboard.dat");
        LoadLeaderboard();
        RefreshUI();
    }

    void Start()
    {
        if(rows == null)
        {
            SetList();
        }
    }

    private void SetList()
    {
        SubmitScore("AAA", 600);
        SubmitScore("BBB", 540);
        SubmitScore("CCC", 480);
        SubmitScore("DDD", 450);
        SubmitScore("EEE", 360);
        SubmitScore("FFF", 310);
        SubmitScore("GGG", 240);
        SubmitScore("HHH", 190);
        SubmitScore("III", 120);
        SubmitScore("JJJ", 50);
    }

    public void SubmitScore(float highscore)
    {
        SubmitScore(GetPlayerName(), highscore);
    }

    public void SubmitScore(string playerName, float highscore)
    {
        LeaderboardEntry existing = entries.Find(entry => entry.nama == playerName);
        if (existing != null)
        {
            if (highscore > existing.highscore) existing.highscore = highscore;
        }
        else
        {
            entries.Add(new LeaderboardEntry(playerName, highscore));
        }

        entries.Sort((a, b) => b.highscore.CompareTo(a.highscore));
        if (entries.Count > maxEntries)
            entries.RemoveRange(maxEntries, entries.Count - maxEntries);

        SaveLeaderboard();
        RefreshUI();
    }

    public List<LeaderboardEntry> GetEntries()
    {
        return entries;
    }

    private string GetPlayerName()
    {
        if (playerNameInput != null && !string.IsNullOrWhiteSpace(playerNameInput.text))
            return playerNameInput.text.Trim();
        return defaultPlayerName;
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void RefreshUI()
    {
        if (rows == null) return;

        for (int i = 0; i < rows.Length; i++)
        {
            if (rows[i] == null) continue;

            bool hasEntry = i < entries.Count;
            if (rows[i].posisi != null) rows[i].posisi.text = hasEntry ? (i + 1).ToString() : "";
            if (rows[i].nama != null) rows[i].nama.text = hasEntry ? entries[i].nama : "";
            if (rows[i].highscore != null) rows[i].highscore.text = hasEntry ? FormatTime(entries[i].highscore) : "";
        }
    }

    private void LoadLeaderboard()
    {
        if (!File.Exists(leaderboardFilePath)) return;

        BinaryFormatter formatter = new BinaryFormatter();
        using (FileStream file = File.Open(leaderboardFilePath, FileMode.Open))
        {
            entries = (List<LeaderboardEntry>)formatter.Deserialize(file);
        }

        if (entries == null) entries = new List<LeaderboardEntry>();

        entries.Sort((a, b) => b.highscore.CompareTo(a.highscore));
        if (entries.Count > maxEntries)
            entries.RemoveRange(maxEntries, entries.Count - maxEntries);
    }

    private void SaveLeaderboard()
    {
        BinaryFormatter formatter = new BinaryFormatter();
        using (FileStream file = File.Create(leaderboardFilePath))
        {
            formatter.Serialize(file, entries);
        }
    }

    public void ResetLeaderboard()
    {
        if (File.Exists(leaderboardFilePath))
        {
            File.Delete(leaderboardFilePath); //hapus file highscore
        }
        SetList();  //set rank default
        RefreshUI();
    }
}
