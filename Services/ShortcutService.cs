using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using project_manager.Models;

namespace project_manager.Services;

public class ShortcutService
{
    private readonly string _dataPath;
    private List<ShortcutModel> _shortcuts;

    public ShortcutService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ProjectManager"
        );
        Directory.CreateDirectory(appDataPath);
        _dataPath = Path.Combine(appDataPath, "shortcuts.json");
        _shortcuts = LoadShortcuts();
    }

    public List<ShortcutModel> GetAllShortcuts()
    {
        return _shortcuts.OrderBy(s => s.SortOrder).ToList();
    }

    public ShortcutModel? GetShortcut(Guid id)
    {
        return _shortcuts.FirstOrDefault(s => s.Id == id);
    }

    public ShortcutModel AddShortcut(string name, string target, ShortcutType type, string iconCode)
    {
        var shortcut = new ShortcutModel
        {
            Name = name,
            Target = target,
            Type = type,
            IconCode = iconCode,
            SortOrder = _shortcuts.Count
        };

        _shortcuts.Add(shortcut);
        SaveShortcuts();
        return shortcut;
    }

    public void UpdateShortcut(ShortcutModel shortcut)
    {
        var index = _shortcuts.FindIndex(s => s.Id == shortcut.Id);
        if (index >= 0)
        {
            shortcut.UpdatedAt = DateTime.Now;
            _shortcuts[index] = shortcut;
            SaveShortcuts();
        }
    }

    public void DeleteShortcut(Guid id)
    {
        var shortcut = _shortcuts.FirstOrDefault(s => s.Id == id);
        if (shortcut != null)
        {
            _shortcuts.Remove(shortcut);
            SaveShortcuts();
        }
    }

    public void OpenShortcut(ShortcutModel shortcut)
    {
        try
        {
            switch (shortcut.Type)
            {
                case ShortcutType.Url:
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = shortcut.Target,
                        UseShellExecute = true
                    });
                    break;

                case ShortcutType.Application:
                    if (File.Exists(shortcut.Target))
                    {
                        Process.Start(shortcut.Target);
                    }
                    break;

                case ShortcutType.Folder:
                    if (Directory.Exists(shortcut.Target))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "explorer.exe",
                            Arguments = shortcut.Target,
                            UseShellExecute = true
                        });
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error opening shortcut: {ex.Message}");
        }
    }

    private List<ShortcutModel> LoadShortcuts()
    {
        if (!File.Exists(_dataPath))
        {
            return new List<ShortcutModel>();
        }

        try
        {
            var json = File.ReadAllText(_dataPath);
            return JsonConvert.DeserializeObject<List<ShortcutModel>>(json) ?? new List<ShortcutModel>();
        }
        catch
        {
            return new List<ShortcutModel>();
        }
    }

    private void SaveShortcuts()
    {
        var json = JsonConvert.SerializeObject(_shortcuts, Formatting.Indented);
        File.WriteAllText(_dataPath, json);
    }
}
