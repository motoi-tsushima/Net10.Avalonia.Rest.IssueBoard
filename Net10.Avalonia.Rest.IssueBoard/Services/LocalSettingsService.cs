using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Net10.Avalonia.Rest.IssueBoard.Services;

public class LocalSettingsService
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Net10.Avalonia.Rest.IssueBoard",
        "settings.json");

    private Dictionary<string, string> _data = new();

    public LocalSettingsService()
    {
        Load();
    }

    public string? Get(string key) =>
        _data.TryGetValue(key, out var value) ? value : null;

    public void Set(string key, string value)
    {
        _data[key] = value;
        Save();
    }

    private void Load()
    {
        if (!File.Exists(FilePath)) return;
        try
        {
            var json = File.ReadAllText(FilePath);
            _data = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
        }
        catch { _data = new(); }
    }

    private void Save()
    {
        var dir = Path.GetDirectoryName(FilePath)!;
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(_data));
    }
}
