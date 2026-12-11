using System;
using System.Collections.Generic;
using UnityEngine;

internal static class BalancingRunSave
{
    private const string StorageKey = "Brotato.BalancingRun.v1";
    private const int HistoryLimit = 30;
    internal static bool ResumeRequested { get; set; }

    [Serializable]
    internal sealed class Pick
    {
        public int choice;
        public string name;
    }

    [Serializable]
    internal sealed class Entry
    {
        public int map;
        public int level;
        public int xp;
        public int gold;
        public string character;
        public long timestamp;
        public string result;
        public int[] minigames;
        public List<Pick> picks;
    }

    [Serializable]
    private sealed class Data
    {
        public Entry checkpoint;
        public List<Entry> history = new List<Entry>();
    }

    private static Data Read()
    {
        string json = PlayerPrefs.GetString(StorageKey, "");
        if (string.IsNullOrEmpty(json)) return new Data();
        try
        {
            var data = JsonUtility.FromJson<Data>(json) ?? new Data();
            data.history ??= new List<Entry>();
            return data;
        }
        catch (ArgumentException)
        {
            return new Data();
        }
    }

    private static void Write(Data data)
    {
        PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    internal static Entry Checkpoint()
    {
        Entry entry = Read().checkpoint;
        return entry != null && entry.map >= 0 && entry.map < 4 && entry.level >= 1 &&
            entry.level <= GameplayProgressionRules.MaxLevel && entry.picks != null ? entry : null;
    }

    internal static Entry[] History() => Read().history.ToArray();

    internal static void Save(Entry entry)
    {
        var data = Read();
        data.checkpoint = entry;
        Write(data);
    }

    internal static void Finish(Entry entry, string result)
    {
        var data = Read();
        AddHistory(data, entry, result);
        data.checkpoint = null;
        Write(data);
    }

    internal static void Abandon()
    {
        var data = Read();
        if (data.checkpoint == null) return;
        AddHistory(data, data.checkpoint, "Bỏ dở");
        data.checkpoint = null;
        Write(data);
    }

    private static void AddHistory(Data data, Entry entry, string result)
    {
        entry.result = result;
        entry.timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        entry.picks = null;
        entry.minigames = null;
        data.history.Insert(0, entry);
        if (data.history.Count > HistoryLimit)
            data.history.RemoveRange(HistoryLimit, data.history.Count - HistoryLimit);
    }

    internal static string MapName(int index) => index switch
    {
        0 => "Forest", 1 => "Moon", 2 => "Inferno", 3 => "Tundra", _ => "?"
    };
}

