using System;
using System.Collections.ObjectModel;

namespace project_manager.Models;

public class ProjectModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime LastAccessedAt { get; set; } = DateTime.Now;
    public string IconColor { get; set; } = "#FF6B9D";
    public ObservableCollection<DocumentModel> Documents { get; set; } = new();
    public ObservableCollection<CredentialModel> Credentials { get; set; } = new();
}
