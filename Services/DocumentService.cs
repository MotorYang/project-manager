using System;
using System.Collections.Generic;
using System.Linq;
using project_manager.Models;

namespace project_manager.Services;

public class DocumentService
{
    private readonly ProjectService _projectService;

    public DocumentService(ProjectService projectService)
    {
        _projectService = projectService;
    }

    public DocumentModel CreateDocument(Guid projectId, string title, string content = "")
    {
        var project = _projectService.GetProject(projectId);
        if (project == null)
        {
            throw new InvalidOperationException("Project not found");
        }

        var document = new DocumentModel
        {
            Title = title,
            Content = content,
            ProjectId = projectId
        };

        project.Documents.Add(document);
        _projectService.UpdateProject(project);

        return document;
    }

    public void UpdateDocument(Guid projectId, Guid documentId, string title, string content)
    {
        var project = _projectService.GetProject(projectId);
        if (project == null) return;

        var document = project.Documents.FirstOrDefault(d => d.Id == documentId);
        if (document == null) return;

        document.Title = title;
        document.Content = content;
        document.UpdatedAt = DateTime.Now;

        _projectService.UpdateProject(project);
    }

    public void DeleteDocument(Guid projectId, Guid documentId)
    {
        var project = _projectService.GetProject(projectId);
        if (project == null) return;

        var document = project.Documents.FirstOrDefault(d => d.Id == documentId);
        if (document == null) return;

        project.Documents.Remove(document);
        _projectService.UpdateProject(project);
    }

    public List<DocumentModel> GetProjectDocuments(Guid projectId)
    {
        var project = _projectService.GetProject(projectId);
        return project?.Documents.ToList() ?? new List<DocumentModel>();
    }
}
