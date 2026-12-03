using System;
using System.Collections.Generic;
using System.IO;


public class ActivityLog
{
    private string _filename;
    private Dictionary<string, int> _counts = new Dictionary<string, int>();
    private Dictionary<string, int> _seconds = new Dictionary<string, int>();

    public ActivityLog(string filename)
    {
        _filename = filename;
    }

    public void Load()
    {
        if (!File.Exists(_filename))
        {
            return;
        }

        foreach (string line in File.ReadAllLines(_filename))
        {
            string[] parts = line.Split('|');
            if (parts.Length == 3 && int.TryParse(parts[1], out int count) && int.TryParse(parts[2], out int secs))
            {
                _counts[parts[0]] = count;
                _seconds[parts[0]] = secs;
            }
        }
    }

    public void Record(string activityName, int durationSeconds)
    {
        _counts[activityName] = GetCount(activityName) + 1;
        _seconds[activityName] = GetSeconds(activityName) + durationSeconds;
        Save();
    }

    private void Save()
    {
        List<string> lines = new List<string>();
        foreach (string name in _counts.Keys)
        {
            lines.Add($"{name}|{_counts[name]}|{_seconds[name]}");
        }
        File.WriteAllLines(_filename, lines);
    }

    private int GetCount(string name)
    {
        return _counts.ContainsKey(name) ? _counts[name] : 0;
    }

    private int GetSeconds(string name)
    {
        return _seconds.ContainsKey(name) ? _seconds[name] : 0;
    }

    public void Display()
    {
        Console.Clear();
        Console.WriteLine("Your activity log:\n");

        if (_counts.Count == 0)
        {
            Console.WriteLine("No activities completed yet.");
            return;
        }

        foreach (string name in _counts.Keys)
        {
            Console.WriteLine($"{name}: {_counts[name]} time(s), {_seconds[name]} seconds total");
        }
    }
}