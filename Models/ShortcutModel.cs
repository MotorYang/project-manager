using System;

namespace project_manager.Models;

public enum ShortcutType
{
    Url,
    Application,
    Folder
}

public class ShortcutModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;  // URL, file path, or folder path
    public ShortcutType Type { get; set; }
    public string IconCode { get; set; } = string.Empty; // FontAwesome unicode
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public int SortOrder { get; set; } = 0;  // For manual ordering
}
