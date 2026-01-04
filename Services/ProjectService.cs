using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using project_manager.Models;

namespace project_manager.Services;

public class ProjectService
{
    private readonly string _dataPath;
    private List<ProjectModel> _projects;

    public ProjectService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ProjectManager"
        );
        Directory.CreateDirectory(appDataPath);
        _dataPath = Path.Combine(appDataPath, "projects.json");
        _projects = LoadProjects();
    }

    public List<ProjectModel> GetAllProjects()
    {
        return _projects;
    }

    public ProjectModel? GetProject(Guid id)
    {
        return _projects.FirstOrDefault(p => p.Id == id);
    }

    public ProjectModel AddProject(string name, string path, string description = "")
    {
        if (!Directory.Exists(path))
        {
            throw new DirectoryNotFoundException($"Project path does not exist: {path}");
        }

        var project = new ProjectModel
        {
            Name = name,
            Path = path,
            Description = description,
            IconColor = GetRandomColor()
        };

        _projects.Add(project);
        SaveProjects();
        return project;
    }

    public void UpdateProject(ProjectModel project)
    {
        var index = _projects.FindIndex(p => p.Id == project.Id);
        if (index >= 0)
        {
            _projects[index] = project;
            SaveProjects();
        }
    }

    public void DeleteProject(Guid id)
    {
        var project = _projects.FirstOrDefault(p => p.Id == id);
        if (project != null)
        {
            _projects.Remove(project);
            SaveProjects();
        }
    }

    public void UpdateLastAccessed(Guid id)
    {
        var project = GetProject(id);
        if (project != null)
        {
            project.LastAccessedAt = DateTime.Now;
            SaveProjects();
        }
    }

    private List<ProjectModel> LoadProjects()
    {
        if (!File.Exists(_dataPath))
        {
            return new List<ProjectModel>();
        }

        try
        {
            var json = File.ReadAllText(_dataPath);
            return JsonConvert.DeserializeObject<List<ProjectModel>>(json) ?? new List<ProjectModel>();
        }
        catch
        {
            return new List<ProjectModel>();
        }
    }

    private void SaveProjects()
    {
        var json = JsonConvert.SerializeObject(_projects, Formatting.Indented);
        File.WriteAllText(_dataPath, json);
    }

    private string GetRandomColor()
    {
        var colors = new[]
        {
            "#FF6B9D", "#C44569", "#FFC048", "#FFD93D",
            "#6BCF7F", "#4BCFFA", "#4834DF", "#9C88FF",
            "#FDA7DF", "#FF6348", "#FF9FF3", "#54A0FF"
        };
        var random = new Random();
        return colors[random.Next(colors.Length)];
    }
}
